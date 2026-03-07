using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Unity.MLAgents.Policies;
using Unity.Barracuda;

public class UpdateScore : MonoBehaviour
{
    Text text;

    // Start is called before the first frame update
    void Start()
    {
        text = GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        if (this.name == "Score_P1")
            text.text = "You : " + WinTrigger.ScoreP1;
        else if (this.name == "Score_P2")
            text.text = "Bot : " + WinTrigger.ScoreP2;
    }
}
