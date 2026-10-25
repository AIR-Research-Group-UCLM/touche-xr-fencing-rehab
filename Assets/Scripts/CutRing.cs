using UnityEngine;

public class CutRing : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ring"))
        {
            Vector3 ringCenter = other.bounds.center;
            float impactOffset = Vector3.Distance(transform.position, ringCenter);

            if (HapticManager.instance != null)
            {
                HapticManager.instance.TriggerRingTouch();
            }
            
            if (RingMetricsTracker.instance != null)
            {
                RingMetricsTracker.instance.OnRingHit(impactOffset);
            }

            if (other.transform.parent != null)
            {
                Destroy(other.transform.parent.gameObject);
            }
            else
            {
                Destroy(other.gameObject);
            }

            if (ScoreManager.instance != null)
            {
                ScoreManager.instance.AddPoint();
            }
        }
    }
}