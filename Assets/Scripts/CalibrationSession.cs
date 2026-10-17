using System;
using UnityEngine;

public static class CalibrationSession
{
    private static DateTime appStartTime;
    private static bool initialized = false;

    // Called automatically by Unity at app startup, before loading the first
    // scene. No need to call it manually.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        appStartTime = DateTime.Now;
        initialized = true;
        Debug.Log("[CalibrationSession] Session start: " + appStartTime.ToString("yyyy-MM-dd HH:mm:ss"));
    }

    public static DateTime AppStartTime
    {
        get
        {
            if (!initialized) Init();
            return appStartTime;
        }
    }

    public static bool IsValidForThisSession()
    {
        CalibrationProfile p = LoadProfileQuiet();
        if (p == null) return false;

        DateTime profileTime;
        if (!DateTime.TryParse(p.dateTimeIso, out profileTime))
        {
            Debug.LogWarning("[CalibrationSession] Unreadable profile date: treating it as invalid.");
            return false;
        }

        // A few seconds of tolerance to avoid edge cases at the boundary.
        return profileTime >= AppStartTime.AddSeconds(-5);
    }

    public static string GetStatusText(string noneText, string oldText, string okFormat)
    {
        CalibrationProfile p = LoadProfileQuiet();
        if (p == null) return noneText;

        DateTime profileTime;
        bool parsed = DateTime.TryParse(p.dateTimeIso, out profileTime);
        string when = parsed ? profileTime.ToString("dd/MM HH:mm") : "?";
        string subj = string.IsNullOrEmpty(p.subjectId) ? "?" : p.subjectId;

        if (!parsed || profileTime < AppStartTime.AddSeconds(-5))
            return string.Format(oldText, subj, when);

        return string.Format(okFormat, subj, when);
    }

    public static string CurrentSubjectId()
    {
        if (!IsValidForThisSession()) return "";
        CalibrationProfile p = LoadProfileQuiet();
        return p != null ? p.subjectId : "";
    }

    private static CalibrationProfile LoadProfileQuiet()
    {
        if (!CalibrationProfileStore.Exists()) return null;
        return CalibrationProfileStore.Load();
    }
}
