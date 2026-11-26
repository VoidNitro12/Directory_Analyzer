namespace DirReview;

public class Cli
{
    private Dictionary<string, Command>? _commands;
    // private DirScanner _dirScanner = new DirScanner();
    private FolderNode? _root;
    public int Run(string[] args)
    {
        if (args.Length == 0)
        {
            Console.Error.WriteLine("Usage: dotnet run <path>");
            return 1;
        }

        string path = args[0];

        if (!valid_path(path))
        {
            return 1;
        }
        
        _root = DirScanner.traverse_directory(path);
        
        _commands = BuildCommands();
        
        Console.WriteLine("Use 'help' for info on usage");

        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();

            if (line == null) break;
            
            line = line.Trim();
            if (line.Length == 0) continue;
            
            if (is_exit(line)) break;
            
            if (_commands.TryGetValue(line, out var command)) command.Run(""); // no arguments for now
            else Console.Error.WriteLine($"Unknown command '{line}'");
   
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
        
        AddCommand(new Command(
            "tree", "Prints a tree view of the current directory", 
            ["t"], _ =>
            {
                if (_root != null)
                {
                    Console.WriteLine($"{_root.Name}/");
                    DirScanner.PrintTree(_root);
                }
                    
            }));
        
        AddCommand(new Command("help",  "Prints a list of available commands",
            ["h"], _=>PrintHelp()));
        
        AddCommand(new Command(
            "quit", "Quits the application",
            ["q", "exit"], _=>{})); // quit handled in the loop, this is just for help purposes

        return map;
    }

    private static bool valid_path(string path)
    {
        if (Directory.Exists(path))
        {
            return true;
        }
        
        Console.Error.WriteLine($"{path} is not a valid directory");
        return false;
    }

    private static bool is_exit(string line)
    {
        if (line.Equals("exit", StringComparison.OrdinalIgnoreCase) || 
            line.Equals("quit", StringComparison.OrdinalIgnoreCase) ||
            line.Equals("q", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }
        
        return false;
    }

    private void PrintHelp()
    {   
        if (_commands == null) return;
        foreach (var cmd in _commands.Values.Distinct().OrderBy(c => c.Name))
        {
            var alias = cmd.Alias.Length > 0 ? $"({string.Join(",", cmd.Alias)})" : "";
            Console.WriteLine($"{cmd.Name, -8} - {alias, -16} : {cmd.Help}");
        }
    }
}

public sealed record Command(
    string Name,
    string Help,
    string[] Alias,
    Action<string> Run
    );