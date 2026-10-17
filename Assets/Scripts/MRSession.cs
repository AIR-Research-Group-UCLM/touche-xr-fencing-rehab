using UnityEngine;

public static class MRSession
{
    public static bool MREnabled { get; private set; } = false;

    public static void SetMR(bool enabled)
    {
        MREnabled = enabled;
        Debug.Log("[MRSession] Mixed Reality set to: " + (enabled ? "ON" : "OFF"));
    }

    public static void Toggle()
    {
        SetMR(!MREnabled);
    }
}
