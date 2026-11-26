namespace DirReview;

public static class DirScanner
{
    public static void traverse_directory(string path)
    {

        foreach (string dir in Directory.GetDirectories(path))
        {
            Console.WriteLine(dir);
            traverse_directory(dir);
        }

        foreach (string file in Directory.GetFiles(path))
        {
            Console.WriteLine(file);
        }
		
    }
}