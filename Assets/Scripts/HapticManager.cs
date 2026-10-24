using UnityEngine;
using System.Collections;

public enum DominantHand { Right, Left }

public class HapticManager : MonoBehaviour
{
    public static HapticManager instance;

    public static DominantHand savedDominantHand = DominantHand.Right;

    [Header("Dominant Hand")]
    public DominantHand dominantHand = DominantHand.Right;
    public GameObject rightHandObject;
    public GameObject leftHandObject;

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

    public void TriggerVibration(float frequency, float amplitude, float duration, OVRInput.Controller controller = OVRInput.Controller.None)
    {
        if (controller == OVRInput.Controller.None)
        {
            controller = (dominantHand == DominantHand.Right) 
                ? OVRInput.Controller.RTouch 
                : OVRInput.Controller.LTouch;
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