using System.ComponentModel;
using System.Diagnostics;

namespace DirReview;

public class Cli(DirScanner dirScanner)
{
    private Dictionary<string, Command>? _commands;
    private FolderNode? _root;
    private bool _exitCli;
    public int Run(string[] args)
    {
        if (args.Length == 0)
        {
            Console.Error.WriteLine("Usage: dotnet run <path>");
            return 1;
        }

        string path = args[0];
        
        var result = SetDirectory(path);
        if (result != 0) return result;
        
        _commands = BuildCommands();
        
        Console.WriteLine("Use 'help' for info on usage");

        while (true)
        {
            Console.Write("> ");
            var line = Console.ReadLine();

            if (line == null) break;
            
            line = line.Trim();
            if (line.Length == 0) continue;
            
            string[] cmdArgs = [];
            var cmd = " ";
            
            var lineSplit = line.Split(' ');
            if (lineSplit.Length > 1)
            {
                cmd = lineSplit[0];
                lineSplit = lineSplit.Skip(1).ToArray();
                cmdArgs = lineSplit;
            }
            else cmd = line;
            

            if (_commands.TryGetValue(cmd, out var command)) command.Run(cmdArgs); 
            else Console.Error.WriteLine($"Unknown command '{cmd}'");
                
            if (_exitCli) break;
   
        }
        
        return 0;
    }

    private Dictionary<string, Command> BuildCommands()
    {
        var map = new Dictionary<string, Command>(StringComparer.OrdinalIgnoreCase);

        void AddCommand(Command command)
        {
            map[command.Name] = command;
            foreach (var alias in command.Alias) map[alias] = command;
        }
        
        // just used for commands that don't take arguments for now instead of flat out
        // ignoring them
        bool ValidArgs(string[] args, string cmdName)
        {
            if (args.Length != 0)
            {
                Console.WriteLine($"Unrecognised arguments '{args}' for command '{cmdName}'");
                return false;
            }

            return true;
        }


        var treeArgs = new Dictionary<string, string>
        {
            ["-c"] = "Print the tree output to stdout (Default)",
            ["-f"] = "Print the tree output to a text file. Usage '-f /path'"
        };
        AddCommand(new Command(
            "tree", "Prints a tree view of the current directory", 
            ["t"], treeArgs, args=>
            {
                if (_root == null)
                {
                    Console.Error.WriteLine("No root directory found");
                    return;
                }

                bool toConsole = true;
                
                if (args.Length == 0)
                {
                    dirScanner.PrintTree(_root, toConsole);
                    return;
                }

                if (args[0] == "-h")
                {
                    PrintCmdHelp(treeArgs);
                    return;
                }

                string path = "";
                if (args[0] == "-c") toConsole = true;
                else if (args[0] == "-f")
                {
                    toConsole = false;
                    if (args.Length > 1) path = args[1];
                }
                
                dirScanner.PrintTree(_root, toConsole, path);
            }));
        
        AddCommand(new Command("help",  "Prints a list of available commands",
            ["h"], [], args =>
            {
                if (!ValidArgs(args, "help")) return;
                
                PrintHelp();
            }));
        
        AddCommand(new Command(
            "quit", "Quits the application",
            ["q", "exit"], [], args =>
            {
                if (!ValidArgs(args, "quit")) return;
                
                _exitCli = true;
            })); 
        
        AddCommand(new Command(
            "scan", "Codebase Scan using tokei. Use scan -h for tokei help",
            ["s"], [], args =>
            {
                if (_root == null)
                {
                    Console.Error.WriteLine("No root directory found");
                    return;
                }
                _ = RunProcess("tokei", $"{_root.FullPath} {string.Join(" ", args)}");
            })); 
        
        AddCommand(new Command(
            "set", "Changes the root directory",
            ["sd"], [], args =>
            {
                SetDirectory(args[0]);
            })); 
        
        AddCommand(new Command(
            "show", "Shows the current root directory",
            ["sh"], [], args =>
            {
                
                if (!ValidArgs(args, "show")) return;
                
                if (_root == null)
                {
                    Console.Error.WriteLine("No root directory found");
                    return;
                }
                
                Console.WriteLine($"{_root.FullPath}");
            })); 

        return map;
    }

    private static bool IsValidPath(string path)
    {
        if (Directory.Exists(path))
        {
            return true;
        }
        
        Console.Error.WriteLine($"{path} is not a valid directory");
        return false;
    }
    
    private void PrintHelp()
    {   
        if (_commands == null) return;
        Console.WriteLine("Use command -h for details");
        foreach (var cmd in _commands.Values.Distinct().OrderBy(c => c.Name))
        {
            var alias = cmd.Alias.Length > 0 ? $"({string.Join(",", cmd.Alias)})" : "";
            Console.WriteLine($"{cmd.Name, -8} - {alias, -16} : {cmd.Help}");
        }
    }

    private void PrintCmdHelp(Dictionary<string, string> validArgs)
    {
        foreach (var arg in validArgs.Keys.OrderBy(s => s))
        {
            Console.WriteLine($"{arg, -8}: {validArgs.GetValueOrDefault(arg)}");
        }
    }

    private async Task<int> RunProcess(string filename, string args, int timeoutMs = 10_000)
    {
        try
        {
            var psi = new ProcessStartInfo(filename, args)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };

            using var process = Process.Start(psi);
            if (process is null)
            {
                await Console.Error.WriteLineAsync($"{filename} returned null");
                return 1;
            }
            // ReadToEnd() on stdout blocks until the subprocess closes its stdout pipe.
            // so tts Async and both are read at once here so that doesn't happen
            var stdoutTask = process.StandardOutput.ReadToEndAsync();
            var stderrTask = process.StandardError.ReadToEndAsync();

            if (!process.WaitForExit(timeoutMs))
            {
                try
                {
                    process.Kill(entireProcessTree: true);
                }
                catch
                {
                    // ignored
                }

                await Console.Error.WriteLineAsync($"Tokei timed out after {timeoutMs} milliseconds");
                return 1;
            }
            
            string stdout = await stdoutTask;
            string stderr = await stderrTask;

            if (process.ExitCode == 0)
                Console.WriteLine(stdout.Trim());
            else
                // In case the error output is empty since sometimes it is
                await Console.Error.WriteLineAsync(stderr.Trim().Length > 0 ? stderr.Trim() : stdout.Trim());

            return process.ExitCode;
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == 2)
        {
            await Console.Error.WriteLineAsync($"{filename} not found. Make sure it is installed ");
            return 1;
        }
        catch (Exception e)
        {
            Console.Error.WriteLine(e);
            throw;
        }
    }

    private int SetDirectory(string dir)
    {
        if (!IsValidPath(dir))
        {
            return 1;
        }
        
        _root = dirScanner.TraverseDirectory(dir);
        return 0;
    }
    
}

public sealed record Command(
    string Name,
    string Help,
    string[] Alias,
    Dictionary<string, string> ValidArgs,
    Action<string[]> Run
    );