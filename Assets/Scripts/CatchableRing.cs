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

    public void GetCaught(Transform guardTarget)
    {
        if (isCaught) return; 
        
        isCaught = true;
        slideTarget = guardTarget;

        if (rb != null)
        {
            rb.isKinematic = true; 
            rb.useGravity = false;
        }

        transform.SetParent(guardTarget);
        
        if (ScoreManager.instance != null) 
        {
            ScoreManager.instance.AddPoint();
        }
    }

    void Update()
    {
        if (isCaught && slideTarget != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, slideTarget.position, slideSpeed * Time.deltaTime);
            
            transform.rotation = Quaternion.Lerp(transform.rotation, slideTarget.rotation, Time.deltaTime * 5f);
        }
        else if (!isCaught)
        {
            if (transform.position.y < missHeight)
            {
                if (missSound != null)
                {
                    AudioSource.PlayClipAtPoint(missSound, transform.position);
                }
                Destroy(gameObject);
            }
        }
    }
}