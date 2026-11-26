namespace DirReview;

public static class DirScanner
{
    public static FolderNode traverse_directory(string path)
    {
        var folderNode = new FolderNode(Path.GetFileName(path), path);
        
        foreach (string filePath in Directory.GetFiles(path))
        {
            var fileNode = new FileNode(
                Path.GetFileName(filePath),
                filePath);
            
            folderNode.Files.Add(fileNode);
        }
        
        foreach (string dirPath in Directory.GetDirectories(path))
        {
            folderNode.Folders.Add(traverse_directory(dirPath));
        }
		
        return folderNode;
    }

    public static void PrintTree(FolderNode root, string indent = "")
    {
        int total =  root.Files.Count + root.Folders.Count;
        int i = 0;
        
        foreach (FileNode fileNode in root.Files)
        {
            bool last = (++i == total);
            Console.WriteLine($"{indent}{(last ? "└──" : "├──")}{fileNode.Name}");
        }

        foreach (FolderNode sub in root.Folders)
        {
            bool last = (++i == total);
            Console.WriteLine($"{indent}{(last ? "└──" : "├──")}{sub.Name}/");
            PrintTree(sub, indent + (last? "  ":"│ "));
        }

    }
}

public abstract record Node(string Name, string Path);

public record FolderNode(string Name, string Path): Node(Name, Path)
{
    public List<FolderNode> Folders { get;} = [];
    public List<FileNode> Files { get;} = [];
}

public record FileNode(string Name, string Path): Node(Name, Path)
{
   
}