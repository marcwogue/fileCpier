namespace folderCpier;

public class CpierInstence
{
    public ReadConfig.PathInfo Source { get; set; }
    public ReadConfig.PathInfo Destination { get; set; }

    private string _enviroment { get; set; }

    public CpierInstence(ReadConfig.PathInfo source, ReadConfig.PathInfo destination)
    {
        Source = source;
        Destination = destination;
        _enviroment = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
    }

    private string ResolvePath(ReadConfig.PathInfo info)
    {
        if (info.Rooted)
        {
            return Path.GetFullPath(info.Path); // absolu
        }
        else
        {
            return Path.Combine(_enviroment, info.Path); // relatif à l'user profile
        }
    }

    public bool CopyFolder()
    {
        var source = ResolvePath(Source);
        var destination = ResolvePath(Destination);

        try
        {
            if (!Directory.Exists(source))
            {
                Console.WriteLine($"Le dossier source n'existe pas.\nSource : {source}\nDestination : {destination}");
                return false;
            }

            if (!Directory.Exists(destination))
            {
                Console.WriteLine("Le dossier destination n'existe pas, création...");
                Directory.CreateDirectory(destination);
                Console.WriteLine("Création terminée");
            }

            string[] files = Directory.GetFiles(source);
            Console.WriteLine("Début de la copie...");
            if (files.Length == 0)
            {
                Console.WriteLine("Aucun fichier trouvé, copie terminée");
                return false;
            }

            foreach (var file in files)
            {
                string fileName = Path.GetFileName(file);
                string destinationFileName = Path.Combine(destination, fileName);
                Console.WriteLine($"Copie de {fileName} vers {destinationFileName}");
                File.Copy(file, destinationFileName, true);
            }
            Console.WriteLine("Copie terminée");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }

        return true;
    }

    public bool CopyFile(string sourceFile, string destinationFolder)
    {
        var source = ResolvePath(new ReadConfig.PathInfo(sourceFile, Path.IsPathRooted(sourceFile)));
        var destination = ResolvePath(new ReadConfig.PathInfo(destinationFolder, Path.IsPathRooted(destinationFolder)));

        if (!Directory.Exists(destination))
        {
            Directory.CreateDirectory(destination);
        }

        try
        {
            string file = Path.GetFileName(source);
            string filedestination = Path.Combine(destination, file);
            File.Copy(source, filedestination, true);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        return true;
    }
}
