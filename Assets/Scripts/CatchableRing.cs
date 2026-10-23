using UnityEngine;

public class CatchableRing : MonoBehaviour
{
    public float slideSpeed = 3f;
    
    [Header("Miss Settings")]
    public float missHeight = 0f;
    public AudioClip missSound;

    private Rigidbody rb;
    private bool isCaught = false;
    private Transform slideTarget; 

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }
    }

    public bool GetCaught(Transform guardTarget)
    {
        if (isCaught) return false; 
        
        isCaught = true;
        slideTarget = guardTarget;

        if (rb != null)
        {
            rb.isKinematic = true; 
            rb.useGravity = false;
        }

        transform.SetParent(guardTarget);

        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (Collider col in colliders)
        {
            col.enabled = false;
        }
        
        if (ScoreManager.instance != null) 
        {
            ScoreManager.instance.AddPoint();
        }

        return true;
    }

    private bool isDestroyed = false;

    void Update()
    {
        if (isDestroyed) return;

        if (isCaught && slideTarget != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, slideTarget.position, slideSpeed * Time.deltaTime);
            
            transform.rotation = Quaternion.Lerp(transform.rotation, slideTarget.rotation, Time.deltaTime * 5f);
        }
        else if (!isCaught)
        {
            if (transform.position.y < missHeight)
            {
                isDestroyed = true;

                if (RingCatchMetricsTracker.instance != null)
                {
                    RingCatchMetricsTracker.instance.OnRingMissed();
                }

                if (missSound != null)
                {
                    AudioSource.PlayClipAtPoint(missSound, transform.position);
                }
                Destroy(gameObject);
            }
        }
    }
}