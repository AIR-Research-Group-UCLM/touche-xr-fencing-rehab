using System;
using System.IO;
using UnityEngine;

public static class CalibrationProfileStore
{
    private const string FileName = "calibration_profile.json";
    private static string TargetFolder()
    {
        return RecordsPaths.Calibration;
    }

    public static string FullPath()
    {
        return Path.Combine(TargetFolder(), FileName);
    }

    private static string ArchiveFileName(CalibrationProfile profile)
    {
        string subj = string.IsNullOrEmpty(profile.subjectId) ? "S00" : SanitizeName(profile.subjectId);
        string stamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
        return "calibration_" + subj + "_" + stamp + ".json";
    }

    public static string ArchivePath(CalibrationProfile profile)
    {
        return Path.Combine(TargetFolder(), ArchiveFileName(profile));
    }

    // Cleans the subject id of characters that are invalid for a file name.
    private static string SanitizeName(string s)
    {
        foreach (char c in Path.GetInvalidFileNameChars())
            s = s.Replace(c, '_');
        return s.Replace(' ', '_');
    }

    public static bool Save(CalibrationProfile profile)
    {
        if (profile == null)
        {
            Debug.LogError("[CalibrationProfileStore] Null profile, nothing to save.");
            return false;
        }

        try
        {
            if (string.IsNullOrEmpty(profile.dateTimeIso))
                profile.dateTimeIso = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");
            if (string.IsNullOrEmpty(profile.appVersion))
                profile.appVersion = Application.version;

            string json = JsonUtility.ToJson(profile, true);

            // 1) archive file (history, unique per date-time)
            string archivePath = ArchivePath(profile);
            File.WriteAllText(archivePath, json);

            // 2) fixed "latest" file (the one the scenes load)
            File.WriteAllText(FullPath(), json);

            Debug.Log("[CalibrationProfileStore] Saved.\n  Archive: " + archivePath +
                      "\n  Latest:  " + FullPath());
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError("[CalibrationProfileStore] Error while saving: " + e.Message);
            return false;
        }
    }

    public static CalibrationProfile Load()
    {
        try
        {
            string path = FullPath();
            if (!File.Exists(path))
            {
                Debug.LogWarning("[CalibrationProfileStore] No profile found in: " + path);
                return null;
            }

            string json = File.ReadAllText(path);
            CalibrationProfile profile = JsonUtility.FromJson<CalibrationProfile>(json);
            Debug.Log("[CalibrationProfileStore] Profile loaded from: " + path);
            return profile;
        }
        catch (Exception e)
        {
            Debug.LogError("[CalibrationProfileStore] Error while loading: " + e.Message);
            return null;
        }
    }

    public static bool Exists()
    {
        return File.Exists(FullPath());
    }
}
