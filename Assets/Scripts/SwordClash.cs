using UnityEngine;

public class SwordClash : MonoBehaviour
{
    [Header("Audio & Feedback")]
    public AudioClip clashSound;
    public float minVelocityForSound = 0.5f;
    public float clashCooldown = 0.2f;

    private float lastClashTime = 0f;

    void OnCollisionEnter(Collision collision)
    {
        if (Time.time - lastClashTime > clashCooldown)
        {
            if (collision.relativeVelocity.magnitude > minVelocityForSound)
            {
                if (clashSound != null)
                {
                    AudioSource.PlayClipAtPoint(clashSound, collision.contacts[0].point);
                }

                if (HapticManager.instance != null)
                {
                    HapticManager.instance.TriggerVibration(1f, 0.8f, 0.1f, OVRInput.Controller.RTouch);
                }

                lastClashTime = Time.time;

                if (TrainingMetricsTracker.instance != null)
                {
                    TrainingMetricsTracker.instance.OnParry();
                }
            }
        }
    }
}
