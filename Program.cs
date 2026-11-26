using System.Text.Json;
using DirReview;

if (args.Length == 0)
{
    Console.WriteLine("Usage: dotnet run <path>");
    return 1;
}

string path = args[0];
FolderNode root =  DirScanner.traverse_directory(path);
string json = JsonSerializer.Serialize(root, new JsonSerializerOptions { WriteIndented = true });

Console.WriteLine(json);

return 0;