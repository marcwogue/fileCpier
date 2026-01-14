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
                if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith("#"))
                    continue; // ignore les lignes vides ou commentaires

                var parts = line.Split('=', 2);
                if (parts.Length == 2)
                {
                    _config[parts[0].Trim()] = parts[1].Trim();
                    Console.WriteLine(parts[0] + " and " + parts[1]);
                }
            }

            foreach (var kvp in _config)
            {
                Console.WriteLine($"key: {kvp.Key} ; value: {kvp.Value}");
            }
        }

        // Structure de retour
        public record PathInfo(string Path, bool Rooted);

        public PathInfo GetSources()
        {
            if (!_config.TryGetValue("source", out var source))
                throw new InvalidOperationException("Clé 'source' manquante dans configure.ini");

            // rooted = true si chemin absolu
            bool rooted = Path.IsPathRooted(source);
            return new PathInfo(source, rooted);
        }

        public PathInfo GetDestination()
        {
            if (!_config.TryGetValue("destination", out var dest))
                throw new InvalidOperationException("Clé 'destination' manquante dans configure.ini");

            bool rooted = Path.IsPathRooted(dest);
            return new PathInfo(dest, rooted);
        }
        
        public bool CopyType()
        {
            if (!_config.TryGetValue("copyFile", out var copyType))
                throw new InvalidOperationException("Clé 'copyFile' manquante dans configure.ini");

            return copyType == "true";
        }
    }
}