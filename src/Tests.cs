using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Web.Script.Serialization;

// Separate entry point for the test executable. No game or launcher is run.
static class Tests
{
    static readonly JavaScriptSerializer Json = new JavaScriptSerializer();
    const string Config = "launcher-config.json";
    const string GameExe = "game_scarlett_master.exe";

    static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    static void MustFail(Action action, string message)
    {
        try { action(); }
        catch (Exception) { return; }
        throw new InvalidOperationException(message);
    }

    static string OldConfig(string game, string old)
    {
        return Json.Serialize(new {
            paths = new {
                gameDir = game, larpExe = Path.Combine(old, "vodka.exe"),
                dataDir = Path.Combine(old, "data"), cacheDir = Path.Combine(old, "cache")
            },
            rainFixDefaultV090 = false
        });
    }

    static void CheckReader(string root, string old, string game, string invalidGame)
    {
        string file = Path.Combine(old, Config);
        Check(Transfer.ReadGame(file) == String.Empty, "Fehlende Konfiguration");
        foreach (string input in new[] {
            "", "{", "null", "[]", "{}", "{\"paths\":null}", "{\"paths\":{\"gameDir\":42}}",
            OldConfig("", old), OldConfig(Path.GetFileName(game), old),
            OldConfig(@"\\localhost\VODKA-Testfreigabe\Spiel", old),
            OldConfig(Path.Combine(root, "fehlt"), old), OldConfig(invalidGame, old),
            OldConfig(Path.Combine(game, GameExe), old)
        }) {
            File.WriteAllText(file, input);
            Check(Transfer.ReadGame(file) == String.Empty, "Ungueltige Spielangabe akzeptiert: " + input);
        }
        string valid = OldConfig(game, old);
        File.WriteAllText(file, valid);
        Check(Transfer.ReadGame(file) == game, "Spielpfad aus alter Konfiguration fehlt");
        Check(File.ReadAllText(file) == valid, "Alte Konfiguration beim Lesen veraendert");
    }

    static void CheckPayload(string destination)
    {
        // Compare each installed file to the embedded release, including shader metadata.
        Assembly assembly = Assembly.GetExecutingAssembly();
        foreach (string resource in assembly.GetManifestResourceNames()) {
            using (Stream stream = assembly.GetManifestResourceStream(resource)) {
                if (stream.ReadByte() != 'P' || stream.ReadByte() != 'K') continue;
                stream.Position = 0;
                using (var zip = new ZipArchive(stream, ZipArchiveMode.Read))
                using (var hash = SHA256.Create()) {
                    var entries = zip.Entries.Where(e => e.Name.Length != 0).ToArray();
                    Check(entries.Length == 201, "Unerwartete Anzahl Paketdateien");
                    Check(entries.Count(e => e.FullName.StartsWith("shader-replace/", StringComparison.Ordinal)) == 184,
                        "Unvollstaendiges Shaderpaket");
                    var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (var entry in entries) {
                        string path = Path.GetFullPath(Path.Combine(destination, entry.FullName));
                        Check(path.StartsWith(destination + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                            && paths.Add(path), "Ungueltiger oder doppelter Archivpfad: " + entry.FullName);
                        using (Stream expected = entry.Open())
                        using (Stream actual = File.OpenRead(path)) {
                            Check(actual.Length == entry.Length && hash.ComputeHash(actual).SequenceEqual(hash.ComputeHash(expected)),
                                "Inhalt weicht vom Archiv ab: " + entry.FullName);
                        }
                    }
                    Check(Directory.GetFiles(destination, "*", SearchOption.AllDirectories).Length == entries.Length + 2,
                        "Weitere Dateien neben Paket, Konfiguration und portablem Marker");
                    return;
                }
            }
        }
        throw new InvalidOperationException("Eingebettetes ZIP fehlt");
    }

    static void CheckInstall(string destination, string game)
    {
        Transfer.Install(destination, game);
        string file = Path.Combine(destination, Config);
        var config = Json.Deserialize<Dictionary<string, object>>(File.ReadAllText(file));
        var paths = (Dictionary<string, object>)config["paths"];
        string core = Path.Combine(destination, "vodka.exe");
        Check(File.Exists(core) && File.Exists(Path.Combine(destination, "vodka-launcher.exe")), "Programme fehlen");
        Check(File.Exists(Path.Combine(destination, "vodka-portable.txt")), "Portabler Marker fehlt");
        Check(Object.Equals(paths["larpExe"], core), "Falscher Core");
        Check(Object.Equals(paths["gameDir"], game), "Falscher Spielpfad");
        Check(Object.Equals(config["rainFixDefaultV090"], true), "rainFixDefaultV090 fehlt");
        foreach (string name in new[] { "data", "cache" }) {
            string dir = Path.Combine(destination, name);
            Check(Object.Equals(paths[name + "Dir"], dir), "Falscher Pfad fuer " + name);
            Check(Directory.GetFileSystemEntries(dir).Length == 0, "Neuer Ordner ist nicht leer: " + name);
        }
        Check(Transfer.ReadGame(file) == game, "Neue Konfiguration nicht lesbar");
    }

    public static int Main(string[] args)
    {
        Check(args.Length == 1 && args[0].Length >= 3 && args[0][1] == ':' &&
            (args[0][2] == '\\' || args[0][2] == '/'), "Absoluten lokalen Testordner angeben");
        string root = Path.GetFullPath(args[0]);
        Check(Directory.Exists(root) && Directory.GetParent(root) != null &&
            (File.GetAttributes(root) & FileAttributes.ReparsePoint) == 0 &&
            Directory.GetFileSystemEntries(root).Length == 0, "Leeren lokalen Testordner angeben");
        string previous = Environment.CurrentDirectory;
        try {
            // The relative game path in the negative test must actually exist.
            Environment.CurrentDirectory = root;
            string old = Directory.CreateDirectory(Path.Combine(root, "VODKA 0.9.2")).FullName;
            string game = Directory.CreateDirectory(Path.Combine(root, "Spiel \u00dc")).FullName;
            string invalid = Directory.CreateDirectory(Path.Combine(root, "Kein Spiel")).FullName;
            string exe = Path.Combine(game, GameExe);
            File.WriteAllText(exe, "Testdatei");
            string slots = Directory.CreateDirectory(Path.Combine(game, "data", "7952987A", "saves")).FullName;
            string save = Path.Combine(slots, "test.sav");
            File.WriteAllText(save, "Original");
            CheckReader(root, old, game, invalid);

            string target = Path.Combine(root, "VODKA 0.9.3 \u00dc");
            MustFail(() => Transfer.Install(invalid, ""), "Bestehender leerer Ordner akzeptiert");
            Check(Directory.GetFileSystemEntries(invalid).Length == 0, "Bestehender Ordner veraendert");
            MustFail(() => Transfer.Install(target, invalid), "Spielordner ohne EXE akzeptiert");
            Check(!Directory.Exists(target), "Teilinstallation bei ungueltigem Spielpfad");
            CheckInstall(target, Transfer.ReadGame(Path.Combine(old, Config)));
            string config = File.ReadAllText(Path.Combine(target, Config));
            MustFail(() => Transfer.Install(target, ""), "Vorhandene Installation ueberschrieben");
            Check(File.ReadAllText(Path.Combine(target, Config)) == config, "Zielkonfiguration veraendert");
            CheckPayload(target);
            CheckInstall(Path.Combine(root, "Ohne Spiel"), "");

            Check(File.ReadAllText(Path.Combine(old, Config)) == OldConfig(game, old) &&
                Directory.GetFileSystemEntries(old).Length == 1, "Alte Installation veraendert");
            Check(File.ReadAllText(exe) == "Testdatei" && File.ReadAllText(save) == "Original" &&
                Directory.GetFileSystemEntries(game, "*", SearchOption.AllDirectories).Length == 5,
                "Spielordner oder Spielstand veraendert");
            Check(Directory.GetFileSystemEntries(root).Length == 5, "Unerwartete Arbeitsdateien");
            Console.WriteLine("OK: Spielpfade, Bestandsschutz, portable Installation und 201 Paketdateien.");
            return 0;
        }
        finally {
            Environment.CurrentDirectory = previous;
        }
    }
}
