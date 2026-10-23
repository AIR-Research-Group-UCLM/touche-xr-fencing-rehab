using UnityEngine;

public class RingCatcherTip : MonoBehaviour
{
    [Header("References")]
    public Transform swordGuard;
    public AudioClip catchedSound;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("CatchableRing"))
        {
            CatchableRing ringScript = other.GetComponentInParent<CatchableRing>();
            
            if (ringScript != null)
            {
                bool justCaught = ringScript.GetCaught(swordGuard);
                if (justCaught)
                {
                    if (RingCatchMetricsTracker.instance != null)
                    {
                        RingCatchMetricsTracker.instance.OnRingCaught(transform.position);
                    }

                    HapticManager.instance.TriggerVibration(0.6f, 0.8f, 0.15f, OVRInput.Controller.RTouch);
                    AudioSource.PlayClipAtPoint(catchedSound, transform.position);
                }
            }
        }
    }
}