using System;
using System.Collections.Generic;
using System.IO;
using DnD.Core;
using UnityEngine;

namespace DnD.App
{
    /// <summary>
    /// Saves each character as its own JSON file under Application.persistentDataPath/characters.
    /// Writes go to a temp file first, so a crash mid-save never corrupts the existing file.
    /// Deleted characters move to a trash folder instead of being erased.
    /// </summary>
    public class CharacterStore
    {
        readonly string folder;
        readonly string trashFolder;
        readonly string exportFolder;

        public CharacterStore(string root = null)
        {
            root ??= Application.persistentDataPath;
            folder = Path.Combine(root, "characters");
            trashFolder = Path.Combine(folder, "trash");
            exportFolder = Path.Combine(root, "exports");
            Directory.CreateDirectory(folder);
        }

        public string Folder => folder;

        public List<Character> LoadAll()
        {
            var result = new List<Character>();
            foreach (var path in Directory.GetFiles(folder, "*.json"))
            {
                try
                {
                    var c = FromJson(File.ReadAllText(path));
                    if (c != null) result.Add(c);
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"Couldn't read {Path.GetFileName(path)}, moved it aside: {e.Message}");
                    TryMove(path, path + ".unreadable");
                }
            }
            result.Sort((a, b) => string.CompareOrdinal(b.modifiedUtc, a.modifiedUtc));
            return result;
        }

        public void Save(Character c)
        {
            c.modifiedUtc = DateTime.UtcNow.ToString("o");
            string path = PathFor(c.id);
            string temp = path + ".tmp";
            File.WriteAllText(temp, ToJson(c, pretty: false));
            if (File.Exists(path)) File.Replace(temp, path, null);
            else File.Move(temp, path);
        }

        public void Delete(Character c)
        {
            string path = PathFor(c.id);
            if (!File.Exists(path)) return;
            Directory.CreateDirectory(trashFolder);
            TryMove(path, Path.Combine(trashFolder, Path.GetFileName(path)));
        }

        /// <summary>Writes a shareable copy and returns its path.</summary>
        public string Export(Character c)
        {
            Directory.CreateDirectory(exportFolder);
            string safeName = string.Join("_", (c.name ?? "character").Split(Path.GetInvalidFileNameChars()));
            string path = Path.Combine(exportFolder, safeName + ".json");
            File.WriteAllText(path, ToJson(c, pretty: true));
            return path;
        }

        /// <summary>Parses exported JSON. Gives the character a new id if one with the same id already exists.</summary>
        public Character Import(string json, IEnumerable<Character> existing)
        {
            var c = FromJson(json);
            if (c == null || c.abilityScores == null) throw new FormatException("This text isn't a character export.");
            foreach (var other in existing)
            {
                if (other.id == c.id)
                {
                    c.id = Guid.NewGuid().ToString("N");
                    break;
                }
            }
            Save(c);
            return c;
        }

        public static string ToJson(Character c, bool pretty) => JsonUtility.ToJson(c, pretty);

        public static Character FromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return null;
            json = json.Trim();
            if (!json.StartsWith("{")) return null;
            var c = JsonUtility.FromJson<Character>(json);
            c?.EnsureValid();
            return c;
        }

        public static Character Duplicate(Character c) =>
            CharacterFactory.Duplicate(c, x => ToJson(x, false), FromJson);

        string PathFor(string id)
        {
            foreach (char ch in id)
                if (!char.IsLetterOrDigit(ch) && ch != '-' && ch != '_') throw new ArgumentException("Invalid character id");
            return Path.Combine(folder, id + ".json");
        }

        static void TryMove(string from, string to)
        {
            try
            {
                if (File.Exists(to)) File.Delete(to);
                File.Move(from, to);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Couldn't move {from}: {e.Message}");
            }
        }
    }
}
