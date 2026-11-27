namespace DirReview;

public class DirScanner
{
    public FolderNode traverse_directory(string path)
    {
        var folderNode = new FolderNode(Path.GetFileName(path), path);
        
        foreach (var filePath in Directory.GetFiles(path))
        {
            var fileInfo = new FileInfo(filePath);
            var fileNode = new FileNode(
                fileInfo.Name,
                filePath,
                fileInfo.Length,
                fileInfo.Extension);
            
            folderNode.Files.Add(fileNode);
        }
        
        foreach (var dirPath in Directory.GetDirectories(path))
        {
            try
            { 
                folderNode.Folders.Add(traverse_directory(dirPath));
            }
            catch (Exception)
            {
                folderNode.Folders.Add(new FolderNode(Path.GetFileName(dirPath), dirPath, true));
            }
            
        }
		
        return folderNode;
    }

    public void PrintTree(FolderNode root, string indent = "")
    {
        var total =  root.Files.Count + root.Folders.Count;
        var i = 0;
        
        foreach (var fileNode in root.Files)
        {
            var last = (++i == total);
            Console.WriteLine($"{indent}{(last ? "└──" : "├──")}{fileNode.Name} : " +
                              $"(size: '{FormatSize(fileNode.Size)}', type: '{fileNode.Extension}')");
        }

        foreach (var sub in root.Folders)
        {
            var last = (++i == total);
            Console.WriteLine($"{indent}{(last ? "└──" : "├──")}{sub.Name}/ {(sub.CantRead ? " No Access": "")}");
            PrintTree(sub, indent + (last? "  ":"│ "));
        }

    }
    
    private static string FormatSize(long bytes) => bytes switch
    {
        < 1024 => $"{bytes} B",
        < 1024 * 1024 => $"{bytes / 1024.0:F1} KB",
        < 1024L * 1024 * 1024 => $"{bytes / (1024.0 * 1024):F1} MB",
        _ => $"{bytes / (1024.0 * 1024 * 1024):F2} GB"
    };
}

public abstract record Node(string Name, string FullPath);

public record FolderNode(string Name, string FullPath, bool CantRead = false): Node(Name, FullPath)
{
    public List<FolderNode> Folders { get;} = [];
    public List<FileNode> Files { get;} = [];
}

public record FileNode(string Name, string FullPath, long Size, string Extension): Node(Name, FullPath);