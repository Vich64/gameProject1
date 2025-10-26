using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloorMovement : MonoBehaviour
{
    public float speed = 5f;

    [Tooltip("X position to reset to when the object reaches minX.")]
    public float resetX = -0.5f;

    [Tooltip("Minimum X position. When reached (or passed) the object will be moved back to resetX.")]
    public float minX = -8.5f;

    // store the Y and Z so only X changes
    private float fixedY;
    private float fixedZ;
    // true when moving left (decreasing X), false when moving right (increasing X)
    private bool movingLeft = true;

    void Start()
    {
        // lock initial Y/Z and force X to the requested start value
        Vector3 p = transform.position;
        fixedY = p.y;
        fixedZ = p.z;
        p.x = resetX;
        transform.position = p;
    }

    void Update()
    {
        float curX = transform.position.x;

        if (movingLeft)
        {
            // move left
            curX -= speed * Time.deltaTime;
            if (curX <= minX)
            {
                curX = minX;
                movingLeft = false; // switch direction to move back right
            }
        }
        else
        {
            // move right back toward resetX
            curX += speed * Time.deltaTime;
            if (curX >= resetX)
            {
                curX = resetX;
                movingLeft = true; // switch direction to move left again
            }
        }

        transform.position = new Vector3(curX, fixedY, fixedZ);
    }
}
