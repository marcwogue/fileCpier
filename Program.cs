// See https://aka.ms/new-console-template for more information


using folderCpier;

public class Program
{
    public static void Main(string[] args)
    {
        var config = new ReadConfig();
        string src = config.GetSources();
        string destination = config.GetDestination();
        var s = new CpierInstence(src, destination);
        s.CopyFolder();
        s.CopyFile("Téléchargements/Splinter Cell_ Deathwatch [Version française]-S1E1-480P.mp4","Téléchargements/post/next");
    }
}