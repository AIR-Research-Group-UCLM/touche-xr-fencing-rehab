using UnityEngine;
using System.Collections;

public class HapticManager : MonoBehaviour
{
    public static HapticManager instance;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    // frequency: velocidad de vibración (0 a 1)
    // amplitude: fuerza de la vibración (0 a 1)
    // duration: tiempo en segundos
    // controller: qué mando vibra (RTouch o LTouch)
    public void TriggerVibration(float frequency, float amplitude, float duration, OVRInput.Controller controller = OVRInput.Controller.RTouch)
    {
        StartCoroutine(VibrationRoutine(frequency, amplitude, duration, controller));
    }

    private IEnumerator VibrationRoutine(float frequency, float amplitude, float duration, OVRInput.Controller controller)
    {
        OVRInput.SetControllerVibration(frequency, amplitude, controller);
        yield return new WaitForSeconds(duration);
        OVRInput.SetControllerVibration(0, 0, controller);
    }
}