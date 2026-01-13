// See https://aka.ms/new-console-template for more information


using folderCpier;

public class Program
{
    public static void Main(string[] args)
    {
        string src = "Téléchargements/post/";
        string dest = "Téléchargements/post/new/";
        var s = new CpierInstence(src, dest);
        s.CopyFolder();
        s.CopyFile("Téléchargements/Splinter Cell_ Deathwatch [Version française]-S1E1-480P.mp4","Téléchargements/post/next");
    }
}