using UnityEngine;
using System.Collections;

public class PlayerHitbox : MonoBehaviour
{
    [Header("Hit Settings")]
    public AudioClip hitSound;
    public float cooldown = 1.0f;
    
    private float lastHitTime = 0f;

    void OnTriggerEnter(Collider other)
    {
        if (Time.time - lastHitTime < cooldown) return;

        if (LayerMask.LayerToName(other.gameObject.layer) == "GhostSword")
        {
            RegisterHit();
        }
    }

    private void RegisterHit()
    {
        lastHitTime = Time.time;
        
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.AddPoint();
            ScoreManager.instance.ChangeState("HIT!", Color.red);
            
            StartCoroutine(ResetStateRoutine());
        }

        if (hitSound != null)
        {
            AudioSource.PlayClipAtPoint(hitSound, transform.position);
        }

        if (HapticManager.instance != null)
        {
            HapticManager.instance.TriggerPlayerHit();
        }

        if (TrainingMetricsTracker.instance != null)
        {
            TrainingMetricsTracker.instance.OnHitReceived();
        }
    }

    private IEnumerator ResetStateRoutine()
    {
        yield return new WaitForSeconds(cooldown);
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.ChangeState("FIGHT!", Color.red);
        }
    }
}
