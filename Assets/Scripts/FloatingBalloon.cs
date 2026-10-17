using UnityEngine;

public class FloatingBalloon : MonoBehaviour
{
    public float speed = 1.5f;
    public Vector3 direction = Vector3.up;

    public bool stopAtHeight = false;
    public float targetHeight = 1.4f;

    void Update()
    {
        if (stopAtHeight && transform.position.y >= targetHeight)
        {
            return; 
        }

        transform.Translate(direction * speed * Time.deltaTime, Space.World);

        if (transform.position.y > 4f || transform.position.z < -2f)
        {
            Destroy(gameObject);
        }
    }
}