using UnityEngine;
using UnityEngine.SceneManagement;
public class PracticeGoal:MonoBehaviour{PracticePlayer player;void OnTriggerEnter2D(Collider2D other){player=other.GetComponent<PracticePlayer>();if(player==null)return;/* TODO: set player.won=true once. */}void OnGUI(){if(player==null||!player.won)return;GUI.Label(new Rect(20,50,250,40),"Level completed");if(GUI.Button(new Rect(20,100,150,50),"Play again")){/* TODO: SceneManager.LoadScene(SceneManager.GetActiveScene().name); */}}}
