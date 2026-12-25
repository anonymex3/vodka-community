// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;

static class Transfer {
    public const string ZipDigest = "9524ffd042e2cceea1941a8af185bdabb9e38f8a466e91385fc3cfa1a49e291a";
    public const string FolderName = "VODKA Community 0.9.3";
    const string GameExe = "game_scarlett_master.exe";

    [DataContract]
    sealed class Document {
        [DataMember] public Locations paths;
        [DataMember] public bool rainFixDefaultV090;
    }

    [DataContract]
    sealed class Locations {
        [DataMember] public string gameDir;
        [DataMember] public string dataDir;
        [DataMember] public string cacheDir;
        [DataMember] public string larpExe;
    }

    static bool Local(string path) {
        if (String.IsNullOrWhiteSpace(path) || path.Length < 3 || !Char.IsLetter(path[0])
            || path[1] != ':' || (path[2] != '\\' && path[2] != '/') || path.IndexOf(':', 2) >= 0)
            return false;
        return new DriveInfo(path.Substring(0, 3)).DriveType == DriveType.Fixed;
    }

    // Do not follow links to a user profile on another machine.
    static bool Plain(string path) {
        if (!Local(path)) return false;
        var full = Path.GetFullPath(path);
        string current = Path.GetPathRoot(full);
        foreach (var piece in full.Substring(current.Length).Split('\\')) {
            if (piece.Length == 0) continue;
            current = Path.Combine(current, piece);
            if ((File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0) return false;
        }
        return true;
    }

    static bool ValidGame(string folder) {
        if (!Plain(folder)) return false;
        var file = Path.Combine(folder, GameExe);
        return File.Exists(file) && Plain(file);
    }

    public static string ReadGame(string configFile) {
        try {
            if (!Plain(configFile)) return "";
            using (var stream = File.OpenRead(configFile)) {
                if (stream.Length == 0 || stream.Length > 1024 * 1024) return "";
                var json = new DataContractJsonSerializer(typeof(Document));
                var config = (Document)json.ReadObject(stream);
                if (config == null || config.paths == null || !ValidGame(config.paths.gameDir)) return "";
                return Path.GetFullPath(config.paths.gameDir);
            }
        } catch (Exception) { return ""; }
    }

    static bool Within(string path, string parent) {
        return (path.TrimEnd('\\') + "\\").StartsWith(parent.TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase);
    }

    static void CheckDestination(string dest, string game) {
        if (!Local(dest) || Path.GetFileName(dest).Length == 0 || dest.Length > 175)
            throw new IOException("TARGET");
        var parent = Path.GetDirectoryName(dest);
        if (String.IsNullOrEmpty(parent) || !Directory.Exists(parent) || !Plain(parent))
            throw new IOException("TARGET");
        if (Directory.Exists(dest) || File.Exists(dest)) throw new IOException("EXISTS");
        for (var dir = new DirectoryInfo(parent); dir != null; dir = dir.Parent) {
            if (File.Exists(Path.Combine(dir.FullName, GameExe)) ||
                File.Exists(Path.Combine(dir.FullName, "vodka-launcher.exe")) ||
                File.Exists(Path.Combine(dir.FullName, "vodka.exe")) ||
                File.Exists(Path.Combine(dir.FullName, "launcher-config.json")) ||
                Directory.Exists(Path.Combine(dir.FullName, "7952987A", "saves")))
                throw new IOException("TARGET");
        }
        if (!String.IsNullOrEmpty(game)) {
            if (!ValidGame(game)) throw new IOException("GAME");
            if (Within(dest, Path.GetFullPath(game))) throw new IOException("TARGET");
        }
    }

    static void Extract(string stage) {
        using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("vodka-win64.zip")) {
            if (stream == null || stream.Length != 27669265) throw new InvalidDataException("ZIP");
            using (var hash = SHA256.Create()) {
                var value = BitConverter.ToString(hash.ComputeHash(stream)).Replace("-", "");
                if (!String.Equals(value, ZipDigest, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("ZIP");
            }
            stream.Position = 0;
            using (var zip = new ZipArchive(stream, ZipArchiveMode.Read)) {
                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var entry in zip.Entries) {
                    if (entry.Name.Length == 0) continue;
                    string path = Path.GetFullPath(Path.Combine(stage, entry.FullName));
                    if (!path.StartsWith(stage + "\\", StringComparison.OrdinalIgnoreCase)
                        || entry.FullName.Contains(":") || !seen.Add(path))
                        throw new InvalidDataException("ZIP");
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    using (var input = entry.Open())
                    using (var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None)) {
                        input.CopyTo(output);
                        if (output.Length != entry.Length) throw new InvalidDataException("ZIP");
                    }
                }
                if (seen.Count != 201 || !seen.Contains(Path.Combine(stage, "vodka-launcher.exe"))
                    || !seen.Contains(Path.Combine(stage, "vodka.exe"))) throw new InvalidDataException("ZIP");
            }
        }
    }

    public static void Install(string destination, string gameDir) {
        if (!Local(destination)) throw new IOException("TARGET");
        var dest = Path.GetFullPath(destination);
        CheckDestination(dest, gameDir);
        var parent = Path.GetDirectoryName(dest);
        string stage = Path.Combine(parent, ".vodka-" + Guid.NewGuid().ToString("N"));
        if (Directory.Exists(stage) || File.Exists(stage)) throw new IOException("TARGET");
        Directory.CreateDirectory(stage);
        bool committed = false;
        try {
            Extract(stage);
            Directory.CreateDirectory(Path.Combine(stage, "cache"));
            Directory.CreateDirectory(Path.Combine(stage, "data"));
            using (File.Open(Path.Combine(stage, "vodka-portable.txt"), FileMode.CreateNew)) {}
            var config = new Document {
                rainFixDefaultV090 = true,
                paths = new Locations {
                    gameDir = String.IsNullOrEmpty(gameDir) ? "" : Path.GetFullPath(gameDir),
                    larpExe = Path.Combine(dest, "vodka.exe"),
                    dataDir = Path.Combine(dest, "data"),
                    cacheDir = Path.Combine(dest, "cache")
                }
            };
            using (var stream = File.Open(Path.Combine(stage, "launcher-config.json"), FileMode.CreateNew))
                new DataContractJsonSerializer(typeof(Document)).WriteObject(stream, config);
            CheckDestination(dest, gameDir);
            Directory.Move(stage, dest);
            committed = true;
        } finally {
            if (!committed) {
                try {
                    if (Directory.Exists(stage) && Plain(stage) && Path.GetDirectoryName(stage) == parent
                        && Path.GetFileName(stage).StartsWith(".vodka-", StringComparison.Ordinal))
                        Directory.Delete(stage, true);
                } catch (IOException) {} catch (UnauthorizedAccessException) {}
            }
        }
    }
}
