using System.Text.Json;
using DirReview;

if (args.Length == 0)
{
    Console.WriteLine("Usage: dotnet run <path>");
    return 1;
}

string path = args[0];
FolderNode root =  DirScanner.traverse_directory(path);
Console.WriteLine($"{root.Name}/");
DirScanner.PrintTree(root);

return 0;