namespace DirReview;

public static class DirScanner
{
    public static FolderNode traverse_directory(string path)
    {
        var folderNode = new FolderNode(Path.GetFileName(path), path);
        
        foreach (string filePath in Directory.GetFiles(path))
        {
            var fileInfo = new FileInfo(filePath);
            var fileNode = new FileNode(
                fileInfo.Name,
                filePath,
                fileInfo.Length,
                fileInfo.Extension);
            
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
            Console.WriteLine($"{indent}{(last ? "└──" : "├──")}{fileNode.Name} : " +
                              $"(size: '{FormatSize(fileNode.Size)}', type: '{fileNode.Extension}')");
        }

        foreach (FolderNode sub in root.Folders)
        {
            bool last = (++i == total);
            Console.WriteLine($"{indent}{(last ? "└──" : "├──")}{sub.Name}/");
            PrintTree(sub, indent + (last? "  ":"│ "));
        }

    }
    
    static string FormatSize(long bytes) => bytes switch
    {
        < 1024 => $"{bytes} B",
        < 1024 * 1024 => $"{bytes / 1024.0:F1} KB",
        < 1024L * 1024 * 1024 => $"{bytes / (1024.0 * 1024):F1} MB",
        _ => $"{bytes / (1024.0 * 1024 * 1024):F2} GB"
    };
}

public abstract record Node(string Name, string Path);

public record FolderNode(string Name, string Path): Node(Name, Path)
{
    public List<FolderNode> Folders { get;} = [];
    public List<FileNode> Files { get;} = [];
}

public record FileNode(string Name, string Path, long Size, string Extension): Node(Name, Path)
{
    public long Size { get; } = Size;
    public string Extension { get; } = Extension;
}