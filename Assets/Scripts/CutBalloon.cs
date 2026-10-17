using UnityEngine;

public class CutBalloon : MonoBehaviour
{
    [Header("Recovery Configuration")]
    public Transform playerHead; 
    public float recoveryDistance = 0.4f; 
    public AudioClip readySound;
    public OVRInput.Controller swordController = OVRInput.Controller.RTouch;
    
    private AudioSource audioSource;
    public AudioClip popSound;
    [HideInInspector] public bool isArmed = true;

    [Header("Visuals")]
    public GameObject explosionPrefab;
    
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (!isArmed && playerHead != null)
        {
            float distance = Vector3.Distance(transform.position, playerHead.position);

            if (distance <= recoveryDistance)
            {
                isArmed = true; 
                ScoreManager.instance.ChangeState("Loaded", Color.green);
                
                if (audioSource != null && readySound != null)
                {
                    audioSource.PlayOneShot(readySound);
                }
                HapticManager.instance.TriggerVibration(0.3f, 0.5f, 0.2f, swordController);
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (isArmed && other.CompareTag("Balloon"))
        {
            if (explosionPrefab != null)
            {
                GameObject explosion = Instantiate(explosionPrefab, other.transform.position, Quaternion.identity);
                Destroy(explosion, 2f); 
            }
            if (popSound != null)
            {
                AudioSource.PlayClipAtPoint(popSound, other.transform.position);
            }
            Destroy(other.gameObject);
            ScoreManager.instance.AddPoint();
            ScoreManager.instance.ChangeState("Unloaded", Color.red);
            isArmed = false;
            HapticManager.instance.TriggerVibration(1f, 1f, 0.1f, swordController);
        }
    }

    public void ResetWeapon()
    {
        isArmed = true;
    }
}