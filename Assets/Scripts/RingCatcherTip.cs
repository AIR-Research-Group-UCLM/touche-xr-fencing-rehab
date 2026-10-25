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

                    if (HapticManager.instance != null)
                    {
                        HapticManager.instance.TriggerRingCaught();
                    }
                    AudioSource.PlayClipAtPoint(catchedSound, transform.position);
                }
            }
        }
    }
}