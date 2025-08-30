using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using UnityEngine.UIElements;
using Unity.MLAgents.Actuators;

public class AgentScript : Agent 
{
    public GameObject scores;
    public GameObject enemy;
    public GameObject puck;
    public GameObject Ter;
    public GameObject Def_Ter;
    public GameObject Back_Ter;
    public GameObject Sec_Back_Ter;
    public GameObject Thi_Back_Ter;
    public GameObject Four_Back_Ter;
    public int a;

    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(transform.localPosition);
        sensor.AddObservation(GetComponent<Rigidbody>().velocity);

        sensor.AddObservation(enemy.transform.localPosition);
        sensor.AddObservation(enemy.GetComponent<Rigidbody>().velocity);

        sensor.AddObservation(puck.transform.localPosition);
        sensor.AddObservation(puck.GetComponent<Rigidbody>().velocity);
    }

    public override void OnEpisodeBegin()
    {
        GetComponent<Rigidbody>().velocity = Vector3.zero;
        puck.GetComponent<Rigidbody>().velocity = Vector3.zero;
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        float reward = 0f;
        scores.TryGetComponent<WinTrigger>(out WinTrigger scoresScript);
        Ter.TryGetComponent<ZoneScript>(out ZoneScript zoneScript);
        Def_Ter.TryGetComponent<ZoneScript>(out ZoneScript DefzoneScript);
        puck.TryGetComponent<PuckCollider>(out PuckCollider puckScript);
        Vector3 puckPos = puck.transform.position;
        Vector3 puckVel = puck.GetComponent<Rigidbody>().velocity;

        if (TryGetComponent<Move_P2>(out Move_P2 mouv))
        {
            mouv.Movements[0] = actions.DiscreteActions[0];
            mouv.Movements[1] = actions.DiscreteActions[1];
            if (actions.DiscreteActions[0] != 0 || actions.DiscreteActions[1] != 0)
                reward -= 0.001f;
        }

        if (zoneScript.puck_in)
        {
            // Reward proximity to puck
            float puckDistance = Vector3.Distance(transform.position, puck.transform.position);
            reward += Mathf.Clamp01(1f - (puckDistance / 5f)) * 0.1f;

            // Bonus for scoring a goal
            if (scoresScript.scoredToFeed != 0)
            {
                if (scoresScript.scoredToFeed * a > 0)
                    reward += 4f;
                else
                    reward -= 8f;
                EndEpisode();
            }

            // Bounds of wall zones
            bool nearWall = Mathf.Abs(puckPos.x) > 4f; 
            bool farmingLikely = nearWall && puckVel.magnitude < 1.0f;

            if (farmingLikely)
            {
                reward -= 0.05f; // discourage stalling by the wall
            }

            // Agent's forward direction (Z axis-based)
            Vector3 agentToPuck = puck.transform.position - transform.position;

            // Ideal shot direction: from puck to enemy goal
            Vector3 puckToGoal = new Vector3(0, 0, 6f * a); // Or enemy goal position.z

            // Normalize directions
            Vector3 agentToPuckDir = agentToPuck.normalized;
            Vector3 puckToGoalDir = (puckToGoal - puck.transform.position).normalized;

            // Reward if the agent is behind the puck and aligned toward goal
            float alignment = Vector3.Dot(agentToPuckDir, puckToGoalDir); // [-1, 1]

            // Only reward if agent is behind the puck
            if (a * puck.transform.position.z < a * transform.position.z)
            {
                reward += Mathf.Clamp(alignment, 0f, 1f) * 0.05f;
            }
            else
            {
                reward -= 0.02f; // Discourage being in front of puck
            }

        }
        else
        {
            // Reward proximity to the def zone
            float puckDistance = Vector3.Distance(transform.position, Def_Ter.transform.position);
            reward += Mathf.Clamp01(1f - (puckDistance / 5f)) * 0.1f;
        }

        if (puck.GetComponent<Rigidbody>().velocity.z * a > 0.5f)
        {
            reward += 0.1f; // Only reward shots going toward enemy goal
        }
        else
        {
            reward -= 0.1f; // Penalize bad direction shots
        }

        reward -= 0.001f;

        if (puckVel.magnitude < 0.2f)
        {
            reward -= 0.005f;
        }

        AddReward(reward);

        if (Input.GetKey(KeyCode.R))
        {
            EndEpisode();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        scores.TryGetComponent<WinTrigger>(out WinTrigger scoresScript);
        if (collision.gameObject.tag == "Puck")
        {
            AddReward(1f);
        }
        if (collision.gameObject.CompareTag("Wall"))
            AddReward(-0.1f);
    }

}

