using UnityEngine;

public class PracticeHazard : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        PracticePlayer p = other.GetComponent<PracticePlayer>();
        if (p != null)
        {
            p.Respawn();
        }
    }
}
