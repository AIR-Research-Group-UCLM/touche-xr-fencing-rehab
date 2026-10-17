using UnityEngine;

public static class SubjectSession
{
    private const int MinNumber = 1;
    private const int MaxNumber = 99;

    private static bool initialized = false;

    public static int SubjectNumber { get; private set; } = 1;

    public static string SubjectId
    {
        get { return "S" + SubjectNumber.ToString("00"); }
    }

    public static void InitializeOnce(string defaultId)
    {
        if (initialized) return;
        initialized = true;

        int n = ParseNumber(defaultId);
        if (n > 0) SubjectNumber = Mathf.Clamp(n, MinNumber, MaxNumber);

        Debug.Log("[SubjectSession] Initial subject: " + SubjectId);
    }

    public static void Next()
    {
        SubjectNumber = (SubjectNumber >= MaxNumber) ? MinNumber : SubjectNumber + 1;
        initialized = true;
        Debug.Log("[SubjectSession] Subject set to: " + SubjectId);
    }

    public static void Previous()
    {
        SubjectNumber = (SubjectNumber <= MinNumber) ? MaxNumber : SubjectNumber - 1;
        initialized = true;
        Debug.Log("[SubjectSession] Subject set to: " + SubjectId);
    }

    public static void SetNumber(int n)
    {
        SubjectNumber = Mathf.Clamp(n, MinNumber, MaxNumber);
        initialized = true;
        Debug.Log("[SubjectSession] Subject set to: " + SubjectId);
    }

    private static int ParseNumber(string id)
    {
        if (string.IsNullOrEmpty(id)) return -1;

        string digits = "";
        foreach (char c in id)
            if (char.IsDigit(c)) digits += c;

        int n;
        return int.TryParse(digits, out n) ? n : -1;
    }
}