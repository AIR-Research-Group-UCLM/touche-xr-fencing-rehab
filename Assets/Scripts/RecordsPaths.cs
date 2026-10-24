using System.IO;
using UnityEngine;

public static class RecordsPaths
{
    private const string RootFolderName = "Records";

    public static string Root
    {
        get
        {
#if UNITY_EDITOR
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            return Path.Combine(projectRoot, RootFolderName);
#else
            return Path.Combine(Application.persistentDataPath, RootFolderName);
#endif
        }
    }

    public static string Calibration { get { return Ensure(Path.Combine(Root, "Calibration")); } }
    public static string Minigames { get { return Ensure(Path.Combine(Root, "Minigames")); } }
    public static string Ghosts { get { return Ensure(Path.Combine(Root, "Ghosts")); } }

    public static string GetMinigameDirectory(string minigame, string difficulty)
    {
        string formattedMinigame = FormatGameName(minigame);

        if (string.Equals(formattedMinigame, "Training", System.StringComparison.OrdinalIgnoreCase))
        {
            return Ensure(Path.Combine(Minigames, formattedMinigame));
        }

        string formattedDifficulty = string.IsNullOrEmpty(difficulty) ? "Normal" : difficulty;
        return Ensure(Path.Combine(Minigames, formattedMinigame, formattedDifficulty));
    }

    private static string FormatGameName(string name)
    {
        if (string.IsNullOrEmpty(name)) return "Unknown";
        return char.ToUpper(name[0]) + name.Substring(1);
    }

    private static string Ensure(string path)
    {
        try
        {
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
        }
        catch (System.Exception e)
        {
            Debug.LogError("[RecordsPaths] Unable to create the folder " + path + ": " + e.Message);
        }
        return path;
    }

    public static void LogPaths()
    {
        Debug.Log("[RecordsPaths] Data Root: " + Root +
                  "\n  Calibration: " + Calibration +
                  "\n  Minigames: " + Minigames +
                  "\n  Ghosts: " + Ghosts);
    }
}
