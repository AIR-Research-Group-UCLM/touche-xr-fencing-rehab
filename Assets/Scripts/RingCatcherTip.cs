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
                ringScript.GetCaught(swordGuard);
                HapticManager.instance.TriggerVibration(0.6f, 0.8f, 0.15f, OVRInput.Controller.RTouch);
                AudioSource.PlayClipAtPoint(catchedSound, transform.position);
            }
        }
    }
}