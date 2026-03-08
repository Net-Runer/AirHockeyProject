using System.Collections.Generic;
using UnityEngine;
using Unity.MLAgents.Policies;
using Unity.Barracuda;

[System.Serializable]
public class ModelGroup
{
    public List<NNModel> models = new List<NNModel>();
}

public class AIDifficultyManager : MonoBehaviour
{
    public BehaviorParameters bp;

    public List<ModelGroup> Models = new List<ModelGroup>();

    public int curr = 3;

    private int lastScoreP1 = 0;
    private int lastScoreP2 = 0;

    private int RlastScoreP1 = 0;
    private int RlastScoreP2 = 0;

    public GameObject P1;
    public GameObject P2;
    public Collider puck;

    float nextSwitchTime = 0f;
    float switchDelay = 1f;

    void Update()
    {
        int scoreP1 = WinTrigger.ScoreP1;
        int scoreP2 = WinTrigger.ScoreP2;

        if (Time.time >= nextSwitchTime)
        {
            if (Input.GetKey(KeyCode.RightArrow))
            {
                if (curr < 6)
                {
                    curr++;
                    bp.Model = Models[curr].models[Random.Range(0, 2)];
                    nextSwitchTime = Time.time + switchDelay;
                }
            }

            if (Input.GetKey(KeyCode.LeftArrow))
            {
                if (curr > 0)
                {
                    curr--;
                    bp.Model = Models[curr].models[Random.Range(0, 2)];
                    nextSwitchTime = Time.time + switchDelay;
                }
            }
        }


        if (scoreP1 != lastScoreP1 || scoreP2 != lastScoreP2)
        {
            if (UpdateDifficulty(scoreP1, scoreP2))
            {
                RlastScoreP1 = scoreP1;
                RlastScoreP2 = scoreP2;
            }

            lastScoreP1 = scoreP1;
            lastScoreP2 = scoreP2;
        }
    }

    public bool UpdateDifficulty(int scoreP1, int scoreP2)
    {
        int score_dif = scoreP1 - scoreP2;

        if (score_dif % 2 == 0)
        {
            int delta = (scoreP1 - RlastScoreP1) - (scoreP2 - RlastScoreP2);

            if (score_dif <= 6 && score_dif >= -6)
            {   
                curr += delta / 2;

                curr = Mathf.Clamp(curr, 0, 7);

                bp.Model = Models[curr].models[Random.Range(0, 2)];

                Debug.Log("Score P1: " + scoreP1 +
                          " | Score P2: " + scoreP2 +
                          " | Difficulty index: " + curr);

                return true;
            }
        } 
        return false;

    }
}