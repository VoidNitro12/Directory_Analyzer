using DirReview;

if (args.Length == 0)
{
    Console.WriteLine("Usage: dotnet run <path>");
    return 1;
}

string path = args[0];
DirScanner.traverse_directory(path);

return 0;