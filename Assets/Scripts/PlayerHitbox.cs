using UnityEngine;
using System.Collections;

public class PlayerHitbox : MonoBehaviour
{
    [Header("Hit Settings")]
    public AudioClip hitSound;
    public float cooldown = 1.0f; // Segundos de invulnerabilidad tras un golpe
    
    private float lastHitTime = 0f;

    void OnTriggerEnter(Collider other)
    {
        // Evitamos que sume 50 toques en un segundo
        if (Time.time - lastHitTime < cooldown) return;

        // Comprobamos si lo que nos ha atravesado es la espada fantasma.
        // Dado que configuramos la matriz de colisiones para que esté en su propia capa:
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
            // Reutilizamos AddPoint que suma +1
            ScoreManager.instance.AddPoint();
            ScoreManager.instance.ChangeState("HIT!", Color.red);
            
            // Volvemos a "FIGHT!" tras el periodo de gracia
            StartCoroutine(ResetStateRoutine());
        }

        if (hitSound != null)
        {
            AudioSource.PlayClipAtPoint(hitSound, transform.position);
        }

        if (HapticManager.instance != null)
        {
            HapticManager.instance.TriggerVibration(1f, 1f, 0.4f, OVRInput.Controller.RTouch);
            HapticManager.instance.TriggerVibration(1f, 1f, 0.4f, OVRInput.Controller.LTouch);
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
