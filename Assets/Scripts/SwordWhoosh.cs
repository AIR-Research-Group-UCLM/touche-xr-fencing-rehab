using UnityEngine;

public class SwordWhoosh : MonoBehaviour
{
    [Header("References")]
    public AudioSource audioSource;

    [Header("Settings")]
    public float velocityThreshold = 3.0f;
    public float cooldown = 0.4f;

    private Vector3 lastPosition;
    private float lastPlayTime = 0f;

    void Start()
    {
        lastPosition = transform.position;
    }

    void Update()
    {
        float velocity = (transform.position - lastPosition).magnitude / Time.deltaTime;
        lastPosition = transform.position;

        if (velocity > velocityThreshold && Time.time > lastPlayTime + cooldown)
        {
            if (audioSource != null && audioSource.clip != null)
            {
                audioSource.pitch = Random.Range(0.85f, 1.15f);
                audioSource.Play();
                lastPlayTime = Time.time;
            }
        }
    }
}