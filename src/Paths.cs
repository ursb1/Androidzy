using System;
using System.IO;
using System.Reflection;

namespace Androidzy
{
    static class Paths
    {
        public const string AvdName = "Androidzy";
        public const string ImageRel = @"system-images\android-34\google_apis_playstore\x86_64";

        public static readonly string AppDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        public static readonly string DataRoot = ResolveDataRoot();
        public static string EnvironmentId = "default";

        public static string EnvironmentRoot
        {
            get { return EnvironmentId == "default" ? DataRoot : Path.Combine(DataRoot, "environments", EnvironmentId); }
        }
        static string sdk = Path.Combine(DataRoot, "sdk");
        public static string Sdk { get { return sdk; } set { sdk = value; } }
        public static string AvdHome { get { return Path.Combine(EnvironmentRoot, "avd"); } }
        public static string LogDir { get { return Path.Combine(EnvironmentRoot, "logs"); } }
        public static string SettingsFile { get { return Path.Combine(EnvironmentRoot, "Androidzy.ini"); } }
        public static string EmuDir { get { return Path.Combine(Sdk, "emulator"); } }
        public static string Emulator { get { return Path.Combine(EmuDir, "emulator.exe"); } }
        public static string Adb { get { return Path.Combine(Sdk, @"platform-tools\adb.exe"); } }
        public static string SystemImage { get { return Path.Combine(Sdk, ImageRel, "system.img"); } }
        public static string UserHome { get { return Path.Combine(EnvironmentRoot, "user-home"); } }
        public static string TempDir { get { return Path.Combine(EnvironmentRoot, "tmp"); } }
        public static int AdbPort
        {
            get { return EnvironmentId == "default" ? 5037 : 5100 + (int)(uint.Parse(EnvironmentId.Substring(0, 8), System.Globalization.NumberStyles.HexNumber) % 20000); }
        }

        public static void EnsureWritableDataRoot()
        {
            Directory.CreateDirectory(DataRoot);
            string probe = Path.Combine(DataRoot, ".androidzy-write-test-" + Guid.NewGuid().ToString("N"));
            using (FileStream f = File.Create(probe)) { }
            File.Delete(probe);
        }

        public static string ShareChoice = "";
        public static string ShareDir
        {
            get
            {
                string env = Environment.GetEnvironmentVariable("ANDROIDZY_SHARE");
                if (!string.IsNullOrEmpty(env)) return env;
                if (!string.IsNullOrEmpty(ShareChoice)) return ShareChoice;
                string legacy = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Androidzy Share");
                return Directory.Exists(legacy) ? legacy : Path.Combine(EnvironmentRoot, "share");
            }
        }
        public static string DefaultShareDir { get { return Path.Combine(EnvironmentRoot, "share"); } }
        public static string DebloatFlag { get { return Path.Combine(AvdHome, AvdName + ".avd", "androidzy-debloated.flag"); } }
        static string ResolveDataRoot()
        {
            string env = Environment.GetEnvironmentVariable("ANDROIDZY_HOME");
            if (!string.IsNullOrEmpty(env)) return Path.GetFullPath(env);
            if (File.Exists(Path.Combine(AppDir, @"sdk\emulator\emulator.exe"))) return AppDir;
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Androidzy");
        }
    }
}
