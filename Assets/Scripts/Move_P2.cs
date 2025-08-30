using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.MLAgents;

public class Move_P2 : MonoBehaviour
{
    private Rigidbody rigidBody;
    public float HandleSpeed = 14f;
    public List<int> Movements = new List<int>();
    private Vector3 maxSpeed;
    public int a;

    public float speed;
    public float latency;
    public float precision_noise;


    // Start is called before the first frame update
    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
        maxSpeed = new Vector3(HandleSpeed, 0, HandleSpeed);
    }

    // Update is called once per frame
    void Update()
    {
        StartCoroutine(DelayedAction());
    }

    IEnumerator DelayedAction()
    {
        yield return new WaitForSeconds(latency);
        if (Movements[0] == 1) // UP
            if (Mathf.Abs(rigidBody.velocity.x) < maxSpeed.x)
                rigidBody.AddForce(-60 * a * speed, 0, Random.Range(-1, 2) * precision_noise, ForceMode.Acceleration);

        if (Movements[0] == 2) // DOWN
            if (rigidBody.velocity.x < maxSpeed.x)
                rigidBody.AddForce(60 * a * speed, 0, Random.Range(-1, 2) * precision_noise, ForceMode.Acceleration);

        if (Movements[1] == 1) // LEFT
            if (Mathf.Abs(rigidBody.velocity.z) < maxSpeed.z)
                rigidBody.AddForce(Random.Range(-1, 2) * precision_noise, 0, -60 * a * speed, ForceMode.Acceleration);

        if (Movements[1] == 2) // RIGHT
            if (rigidBody.velocity.z < maxSpeed.z)
                rigidBody.AddForce(Random.Range(-1, 2) * precision_noise, 0, 60 * a * speed, ForceMode.Acceleration);
    }
}
