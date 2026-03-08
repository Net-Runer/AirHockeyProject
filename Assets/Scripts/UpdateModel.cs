using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Unity.MLAgents.Policies;
using Unity.Barracuda;

public class UpdateModel : MonoBehaviour
{
    Text text;
    public GameObject P2;
    string a = "";
    private BehaviorParameters bp;
    private AIDifficultyManager lvl; 

    // Start is called before the first frame update
    void Start()
    {
        text = GetComponent<Text>();
        bp = P2.GetComponent<BehaviorParameters>();
        lvl = P2.GetComponent<AIDifficultyManager>();
        a = "Model : " + bp.Model;
    }

    // Update is called once per frame
    void Update()
    {
        if (this.name == "Model")
        {
            a = "Level : " + (lvl.curr+1) +
                "\nModel : " + bp.Model; 
            text.text = a[..33];
        }
    }
}
