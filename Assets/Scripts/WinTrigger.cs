using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.MLAgents.Policies;
using Unity.Barracuda;

[System.Serializable]
public class ModelGroup
{
    public List<NNModel> models = new List<NNModel>();
}

public class WinTrigger : MonoBehaviour
{
    public int tick_dif;
    Rigidbody rb;
    public int scoreToWin;
    public static int ScoreP1 = 0;
    public static int ScoreP2 = 0;
    public int ScoreP1toFeed;
    public int ScoreP2toFeed;
    public GameObject P1;
    public GameObject P2;
    public Collider puck;
    public static int scored = 0;
    public int scoredToFeed;
    public bool saw = false;
    [SerializeField] public List<ModelGroup> Models = new List<ModelGroup>();
    private BehaviorParameters bp;
    private int score_dif;
    private Move_P2 mv;

    void Awake()
    {
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
        Application.targetFrameRate = 60;
    }

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        bp = P2.GetComponent<BehaviorParameters>();
        mv = P2.GetComponent<Move_P2>();
        bp.Model = Models[3].models[Random.Range(0, 2)];
    }

    void Update()
    {
        score_dif = ScoreP1 - ScoreP2;
        if (Input.GetKey(KeyCode.R))
            reset();
        ScoreP1toFeed = ScoreP1;
        ScoreP2toFeed = ScoreP2;
        scoredToFeed = scored;
        if (saw)
        {
            scored = 0;
            saw = false;
        }
        if (!saw)
            scored = 0;

        /* Previous version
        if (score_dif >= tick_dif)
        {
            bp.Model = modelHard;
            mv.speed = 1f;
            mv.latency = 0f;
            mv.precision_noise = 0f;
        }
        else if (score_dif <= -tick_dif)
        {
            bp.Model = modelEasy;
            mv.speed = 0.7f;
            mv.latency = 1f;
            mv.precision_noise = 2f;
        }
        else
        {
            bp.Model = modelMedium;
            mv.speed = 0.7f;
            mv.latency = 0f;
            mv.precision_noise = 1f;
        }
        */

    }

    public void reset()
    {
        puck.TryGetComponent<ResetObjects>(out ResetObjects PuckResetObjects);
        P1.TryGetComponent<ResetObjects>(out ResetObjects P1ResetObjects);
        P2.TryGetComponent<ResetObjects>(out ResetObjects P2ResetObjects);
        PuckResetObjects.Reset();
        P1ResetObjects.Reset();
        P2ResetObjects.Reset();
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.tag == "Puck")
        {
            if (this.name == "P1_WinWall")
            {
                ScoreP1++;
                scored = -1;
            }
            else if (this.name == "P2_WinWall")
            {
                ScoreP2++;
                scored = 1;
            }
            if (ScoreP1 == scoreToWin || ScoreP2 == scoreToWin)
                saw = saw;


            score_dif = ScoreP1 - ScoreP2;

            if (score_dif <= 6 && score_dif >= -6)
            {
                if (score_dif == 0)
                {
                    bp.Model = Models[3].models[Random.Range(0,2)];
                }

                else if (score_dif != 0 && score_dif % 2 == 0)
                {
                    bp.Model = Models[3 + score_dif/2].models[Random.Range(0, 2)];
                }
            }

            reset();
        }


    }
}
