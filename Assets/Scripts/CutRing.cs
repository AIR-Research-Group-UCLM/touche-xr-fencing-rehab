using UnityEngine;

public class CutRing : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ring"))
        {
            Destroy(other.transform.parent.gameObject);
            ScoreManager.instance.AddPoint();
        }
    }
}