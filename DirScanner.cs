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
}

public record FolderNode(string Name, string Path)
{
    public string Name { get;} = Name;
    public string Path { get;} = Path;
    public List<FolderNode> Folders { get;} = [];
    public List<FileNode> Files { get;} = [];
}

public record FileNode(string Name, string Path)
{
    public string Name { get;} =  Name;
    public string Path { get;} =  Path;
}