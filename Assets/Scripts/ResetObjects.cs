using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetObjects : MonoBehaviour
{
    Vector3 initPosition;
    Vector3 initVelocity;
    Quaternion initRotation;
    Rigidbody rigidBody;
    public bool reset = false;
    public bool _puck;

    // Start is called before the first frame update
    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();

        initPosition = rigidBody.position;
        initRotation = rigidBody.rotation;
        initVelocity = rigidBody.velocity;
    }

    public void Reset()
    {
        if (_puck)
            transform.position = new Vector3(initPosition.x + Random.Range(0, 1), initPosition.y, initPosition.z + Random.Range(0, 1));
        else
            transform.position = initPosition;
        transform.rotation = initRotation;
        rigidBody.velocity = Vector3.zero;
        reset = false;
    }
}
