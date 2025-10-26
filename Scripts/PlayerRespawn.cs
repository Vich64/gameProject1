using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public float treshold = 1.33f;

    void FixedUpdate()
    {
        if (transform.position.y < treshold)
        {
            transform.position = new Vector3(-0.06f, 1.33f, -0.07f);
        }
    }
}
