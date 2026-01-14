using System; 
using System.Collections.Generic;
using System.IO;

namespace folderCpier
{
    public class ReadConfig
    {
        private readonly Dictionary<string, string> _config;

        public ReadConfig(string configPath = "configure.ini")
        {
            if (!File.Exists(configPath))
                throw new FileNotFoundException($"Le fichier {configPath} est introuvable.");

            _config = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            Console.WriteLine("reading......");
            foreach (var line in File.ReadAllLines(configPath))
            {
                Console.WriteLine(line);
                Console.WriteLine($"RAW: [{line}]");
                if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith("#"))
                    continue; // ignore les lignes vides ou commentaires

                var parts = line.Split('=', 2);
                if (parts.Length==2)
                {
                    _config[parts[0].Trim()] = parts[1].Trim();
                    Console.WriteLine(parts[0]+"and "+ parts[1]);
                }
            }
            
       


            foreach (var key in _config)
            {
                Console.WriteLine($"key: {key.Key} ; values : {key.Value} ");
            }
        }

        public string GetSources()
        {
            if (!_config.TryGetValue("source", out var source))
                throw new InvalidOperationException("Clé 'source' manquante dans config.ini");

            bool rootSource = _config.TryGetValue("rootSource", out var rootStr) && bool.Parse(rootStr);

            return BuildPath(source, rootSource);
        }

        public string GetDestination()
        {
            if (!_config.TryGetValue("destination", out var dest))
                throw new InvalidOperationException("Clé 'destination' manquante dans config.ini");

            bool rootDest = _config.TryGetValue("rootDestination", out var rootStr) && bool.Parse(rootStr);

            return BuildPath(dest, rootDest);
        }

        private string BuildPath(string path, bool useRoot)
        {
            if (useRoot)
            {
                // construit à partir de la racine du disque
                return Path.GetFullPath(path);
            }
            else
            {
                // construit à partir du dossier utilisateur
                string userFolder = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                return Path.Combine(userFolder, path);
            }
        }
    }
}
