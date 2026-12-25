using UnityEngine;
using Unity.Scripting.LifecycleManagement;

[AutoStaticsCleanup]
public partial class PracticeCoin : MonoBehaviour
{
    public static int count;
    bool collected;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || other.GetComponent<PracticePlayer>() == null) return;
        /* TODO: set collected, increment shared count and remove this coin once. */
    }
}
