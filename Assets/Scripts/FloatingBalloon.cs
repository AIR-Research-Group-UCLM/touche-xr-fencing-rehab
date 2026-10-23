using UnityEngine;

public class FloatingBalloon : MonoBehaviour
{
    public float speed = 1.5f;
    public Vector3 direction = Vector3.up;

    public bool stopAtHeight = false;
    public float targetHeight = 1.4f;

    private bool isDestroyed = false;

    void Update()
    {
        if (isDestroyed) return;

        if (stopAtHeight && transform.position.y >= targetHeight)
        {
            return; 
        }

        transform.Translate(direction * speed * Time.deltaTime, Space.World);

        if (transform.position.y > 4f || transform.position.z < -2f)
        {
            isDestroyed = true;
            if (CompareTag("Ring") || (transform.parent != null && transform.parent.CompareTag("Ring")))
            {
                if (RingMetricsTracker.instance != null)
                {
                    RingMetricsTracker.instance.OnRingMissed();
                }
            }
            else
            {
                if (BalloonMetricsTracker.instance != null)
                {
                    BalloonMetricsTracker.instance.OnBalloonMissed();
                }
            }
            Destroy(gameObject);
        }
    }
}