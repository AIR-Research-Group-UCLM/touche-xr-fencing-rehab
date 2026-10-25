using UnityEngine;
using System.Collections;

public enum DominantHand { Right, Left }

[System.Serializable]
public class HapticProfile
{
    [Range(0f, 1f)] public float frequency = 1.0f;
    [Range(0f, 1f)] public float amplitude = 1.0f;
    public float duration = 0.1f;

    public HapticProfile(float frequency, float amplitude, float duration)
    {
        this.frequency = frequency;
        this.amplitude = amplitude;
        this.duration = duration;
    }
}

public class HapticManager : MonoBehaviour
{
    public static HapticManager instance;

    public static DominantHand savedDominantHand = DominantHand.Right;

    [Header("Dominant Hand")]
    public DominantHand dominantHand = DominantHand.Right;
    public GameObject rightHandObject;
    public GameObject leftHandObject;

    [Header("Haptic Presets")]
    public HapticProfile balloonPopHaptic = new HapticProfile(1.0f, 1.0f, 0.1f);
    public HapticProfile weaponReloadHaptic = new HapticProfile(0.3f, 0.5f, 0.2f);
    public HapticProfile ringTouchHaptic = new HapticProfile(0.6f, 0.8f, 0.15f);
    public HapticProfile ringCaughtHaptic = new HapticProfile(0.6f, 0.8f, 0.15f);
    public HapticProfile swordClashHaptic = new HapticProfile(1.0f, 0.8f, 0.1f);
    public HapticProfile buttonClickHaptic = new HapticProfile(0.5f, 0.5f, 0.1f);
    public HapticProfile playerHitHaptic = new HapticProfile(1.0f, 1.0f, 0.4f);
    public HapticProfile recordingStartHaptic = new HapticProfile(0.5f, 0.5f, 0.2f);
    public HapticProfile recordingEndHaptic = new HapticProfile(0.5f, 0.5f, 0.5f);

    public OVRInput.Controller DominantController
    {
        get
        {
            return (dominantHand == DominantHand.Right) 
                ? OVRInput.Controller.RTouch 
                : OVRInput.Controller.LTouch;
        }
    }

    void Awake()
    {
        instance = this;
        dominantHand = savedDominantHand;
    }

    void Start()
    {
        ApplyDominantHandVisibility();
    }

    public void SetDominantHand(DominantHand hand)
    {
        dominantHand = hand;
        savedDominantHand = hand;
        ApplyDominantHandVisibility();
        Debug.Log($"[HapticManager] Dominant hand set to: {dominantHand}");
    }

    public void ApplyDominantHandVisibility()
    {
        if (dominantHand == DominantHand.Right)
        {
            if (rightHandObject != null) rightHandObject.SetActive(true);
            if (leftHandObject != null) leftHandObject.SetActive(false);
        }
        else if (dominantHand == DominantHand.Left)
        {
            if (leftHandObject != null) leftHandObject.SetActive(true);
            if (rightHandObject != null) rightHandObject.SetActive(false);
        }
    }


    public void TriggerBalloonPop()
    {
        TriggerDominantHand(balloonPopHaptic);
    }

    public void TriggerRingTouch()
    {
        TriggerDominantHand(ringTouchHaptic);
    }

    public void TriggerWeaponReload()
    {
        TriggerDominantHand(weaponReloadHaptic);
    }

    public void TriggerRingCaught()
    {
        TriggerDominantHand(ringCaughtHaptic);
    }

    public void TriggerSwordClash()
    {
        TriggerDominantHand(swordClashHaptic);
    }

    public void TriggerButtonClick()
    {
        TriggerDominantHand(buttonClickHaptic);
    }

    public void TriggerPlayerHit()
    {
        TriggerBothHands(playerHitHaptic);
    }

    public void TriggerRecordingStart()
    {
        TriggerDominantHand(recordingStartHaptic);
    }

    public void TriggerRecordingEnd()
    {
        TriggerDominantHand(recordingEndHaptic);
    }


    public void TriggerDominantHand(HapticProfile profile)
    {
        if (profile == null) return;
        TriggerVibration(profile.frequency, profile.amplitude, profile.duration, DominantController);
    }

    public void TriggerBothHands(HapticProfile profile)
    {
        if (profile == null) return;
        TriggerVibration(profile.frequency, profile.amplitude, profile.duration, OVRInput.Controller.RTouch);
        TriggerVibration(profile.frequency, profile.amplitude, profile.duration, OVRInput.Controller.LTouch);
    }

    public void TriggerVibration(float frequency, float amplitude, float duration, OVRInput.Controller controller = OVRInput.Controller.None)
    {
        if (controller == OVRInput.Controller.None)
        {
            controller = DominantController;
        }

        StartCoroutine(VibrationRoutine(frequency, amplitude, duration, controller));
    }

    private IEnumerator VibrationRoutine(float frequency, float amplitude, float duration, OVRInput.Controller controller)
    {
        OVRInput.SetControllerVibration(frequency, amplitude, controller);
        yield return new WaitForSeconds(duration);
        OVRInput.SetControllerVibration(0, 0, controller);
    }
}