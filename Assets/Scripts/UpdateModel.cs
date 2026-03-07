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

    // Start is called before the first frame update
    void Start()
    {
        text = GetComponent<Text>();
        bp = P2.GetComponent<BehaviorParameters>();
        a = "Model : " + bp.Model;
    }

    // Update is called once per frame
    void Update()
    {
        if (this.name == "Model")
        {
            a = "Model : " + bp.Model;
            text.text = a[..16];
        }
    }
}
