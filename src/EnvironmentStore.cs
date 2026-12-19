using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Androidzy
{
    sealed class AndroidEnvironment
    {
        public string Id;
        public string Name { get; set; }
        public bool IsDefault { get { return Id == "default"; } }
    }

    static class EnvironmentStore
    {
        static string FilePath { get { return Path.Combine(Paths.DataRoot, "environments.ini"); } }

        public static List<AndroidEnvironment> Load()
        {
            List<AndroidEnvironment> result = new List<AndroidEnvironment>();
            try
            {
                foreach (string line in File.ReadAllLines(FilePath))
                {
                    string[] p = line.Split(new char[] { '|' }, 2);
                    if (p.Length == 2 && IsId(p[0]) && p[1].Length > 0 && !p[1].Contains("\r") && !p[1].Contains("\n"))
                        result.Add(new AndroidEnvironment { Id = p[0], Name = p[1] });
                }
            }
            catch { }
            if (!result.Any(e => e.IsDefault)) result.Insert(0, new AndroidEnvironment { Id = "default", Name = "Default (existing environment)" });
            return result;
        }

        public static string SelectedId
        {
            get
            {
                string id = "default";
                try { foreach (string l in File.ReadAllLines(FilePath)) if (l.StartsWith("selected=")) id = l.Substring(9); } catch { }
                return Load().Any(e => e.Id == id) ? id : "default";
            }
        }

        public static void Save(List<AndroidEnvironment> environments, string selected)
        {
            if (!environments.Any(e => e.Id == selected)) throw new InvalidDataException("Select an existing environment.");
            Directory.CreateDirectory(Paths.DataRoot);
            List<string> lines = new List<string> { "selected=" + selected };
            foreach (AndroidEnvironment e in environments) lines.Add(e.Id + "|" + e.Name.Replace("|", " ").Trim());
            File.WriteAllLines(FilePath, lines.ToArray());
        }

        public static string NewId() { return Guid.NewGuid().ToString("N"); }
        static bool IsId(string id) { return id == "default" || id.Length == 32 && id.All(c => Uri.IsHexDigit(c)); }
    }
}
