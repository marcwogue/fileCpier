// See https://aka.ms/new-console-template for more information


using folderCpier;

public class Program
{
    public static void Main(string[] args)
    {
        var config = new ReadConfig();
        var src = config.GetSources();
        var destination = config.GetDestination();
        bool CopyFile = config.CopyType();
        var s = new CpierInstence(src, destination);
        if (CopyFile)
        {
            s.CopyFile(src.Path,destination.Path);
        }
        else
        {
            s.CopyFolder();
        }
    }
}