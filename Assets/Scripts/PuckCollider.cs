using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PuckCollider : MonoBehaviour
{
    public float dist = 0f;
    public float direction = 0f;
    public bool calc = false;
    public bool touched = false;

    private Vector3 old_pos;
    private int count;

    // Start is called before the first frame update
    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Vector3 direction = (transform.position - collision.transform.position).normalized;
            TryGetComponent<Rigidbody>(out Rigidbody rg);
            rg.AddForce(direction * 10f, ForceMode.Impulse); // tweak force as needed
        }
    }

    void Update()
    {
        if (touched)
        {
            count++;
            if (count == 10)
            {
                count = 0;
                dist = old_pos.z - transform.position.z;
                calc = true;
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Handle_P2")
        {
            touched = true;
            old_pos = transform.position;
            count = 0;
            direction = 1;
            calc = false;
        }
        if (collision.gameObject.name == "Handle_P2 (1)")
        {
            touched = true;
            old_pos = transform.position;
            count = 0;
            direction = -1;
            calc = false;
        }
    }
}