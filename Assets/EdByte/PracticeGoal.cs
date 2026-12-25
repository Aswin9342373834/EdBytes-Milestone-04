using UnityEngine;
using UnityEngine.SceneManagement;

public class PracticeGoal : MonoBehaviour
{
    PracticePlayer player;

    void OnTriggerEnter2D(Collider2D other)
    {
        PracticePlayer hitPlayer = other.GetComponent<PracticePlayer>();
        if (hitPlayer == null || hitPlayer.won) return;
        if (PracticeCoin.count < 3) return;
        player = hitPlayer;
        player.won = true;
    }

    void OnGUI()
    {
        if (player == null || !player.won) return;
        GUI.Label(new Rect(20, 50, 250, 40), "Level completed! YOU WIN!");
        if (GUI.Button(new Rect(20, 100, 150, 50), "Play again"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
