using System.Reflection.Metadata;

namespace folderCpier;

public class CpierInstence
{
    public string SourcePath { get; set; }
    public string DestinationPath { get; set; }

    private string _enviroment { get; set; }

    public CpierInstence(string sourcePath, string destinationPath)
    {
        SourcePath = sourcePath;
        DestinationPath = destinationPath;

    }


    public void configure()
    {
        string path = "config.ini";
        var config = new Dictionary<string, string>();
        if (!File.Exists(path))
        {
            File.WriteAllLines(path, new[] { "sourcePath=C:\\Source", "destinationPath=C:\\Destination" });
        }

        
        foreach (var lines in File.ReadAllLines(path))
        {
            if (lines.StartsWith("#") || string.IsNullOrWhiteSpace(lines))
            {
                continue;
            }
            var parts = lines.Split('=');
            Console.WriteLine((lines));
            if (parts.Length == 2)
            {
                config[parts[0].Trim()] = parts[1].Trim();
                Console.WriteLine(parts[0] ,parts[1]);
            }
        }
        if (config.ContainsKey("sourcePath"))
        {
            SourcePath = config["sourcePath"];
        }
        if (config.ContainsKey("destinationPath"))
        {
            DestinationPath = config["destinationPath"];
        }
        Console.WriteLine("here you are defining the source and the destination folder for your copy");
        Console.WriteLine($"source : {SourcePath} ; destination {DestinationPath} ; config: {config}");
        foreach (var VARIABLE in config)
        {
            Console.WriteLine(VARIABLE + "pop");
        }
        
    }
    
    
    public void initialize()
    {
        Console.WriteLine("welcome into the initializer of the folder copier application");
        Console.WriteLine("here you are defining the source and the destination folder for your copy");
        Console.WriteLine("Enter the source path:");
        string sourcePath = Console.ReadLine();
        Console.WriteLine("Enter the destination path:");
        string destinationPath = Console.ReadLine();
        this.SourcePath = sourcePath;
        this.DestinationPath = destinationPath;
    }


    public bool CopyFolder()
    {
        _enviroment = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var source=Path.Combine(_enviroment, SourcePath);
        var destination = Path.Combine(_enviroment, DestinationPath);

        try
        {
            if (!Directory.Exists(source))
            {
                Console.WriteLine($"le dossier de depart n'existe pas , vous ne pouvez donc pas le copier \n source : {source}; \n destination : {destination} ");
                return false;
            }

            if (!Directory.Exists(destination))
            {
                Console.WriteLine("le dossier d'arrivée n'existe pas, creation...........");
                Directory.CreateDirectory(destination);
                Console.WriteLine("création terminée");
            }
            
            string[] files = Directory.GetFiles(source);
            Console.WriteLine("debut de la copie ....................");
            if (files.Length==0)
            {
                Console.WriteLine("aucun fichier trouvée, copie terminée");
                return false;
            }
            
            foreach (var file in files)
            {
                string fileName = Path.GetFileName(file);
                string destinationFileName = Path.Combine(destination, fileName);
                Console.WriteLine($"copie de {fileName} vers {destinationFileName} ; {destination} ");
                File.Copy(file, destinationFileName, true);
                Console.WriteLine($"copie de {fileName} vers {destinationFileName} terminée");
            }
            Console.WriteLine("copie terminée");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
        return false;
    }

    public bool CopyFile(string sourceFile, string destinationFolder)
    {
        string source = Path.Combine(_enviroment, sourceFile);
        string destination = Path.Combine(_enviroment , destinationFolder);
        if (!Directory.Exists(destination))
        {
            Directory.CreateDirectory(destination);
        }
        try
        {
            string file = Path.GetFileName(source);
            string filedestination = Path.Combine(destination, file);
            File.Copy(source,filedestination,true);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        return false;
    }
    
}