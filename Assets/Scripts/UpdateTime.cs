using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Unity.MLAgents.Policies;
using Unity.Barracuda;

public class UpdateTime : MonoBehaviour
{
    Text text;
    float timeElapsed = 0f;

    // Start is called before the first frame update
    void Start()
    {
        text = GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        timeElapsed += Time.deltaTime;

        int minutes = Mathf.FloorToInt(timeElapsed / 60);
        int seconds = Mathf.FloorToInt(timeElapsed % 60);

        if (this.name == "Time")
            text.text = "Time : " + minutes.ToString("00") + ":" + seconds.ToString("00");
    }
}
