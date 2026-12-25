using UnityEngine;
public class PracticeScore:MonoBehaviour{void Awake(){PracticeCoin.count=0;}void OnGUI(){GUI.Label(new Rect(20,10,250,30),"Coins: "+PracticeCoin.count);}}
