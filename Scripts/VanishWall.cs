using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VanishWall : MonoBehaviour
{
    public float moveSpeed = 2f;  // How fast the wall moves
    private bool isMoving = false;
    private float targetX = -25f;  // Target X position

    void Start()
    {
        Collider col = GetComponent<Collider>();
        Debug.Log($"VanishWall START on '{gameObject.name}': Collider present={col != null}, isTrigger={(col != null ? col.isTrigger : false)}, currentX={transform.position.x}, targetX={targetX}, moveSpeed={moveSpeed}");

        GameObject player = null;
        try { player = GameObject.FindWithTag("Player"); } catch { player = null; }
        if (player != null)
        {
            Rigidbody rb = player.GetComponent<Rigidbody>();
            Debug.Log($"VanishWall: Found Player object '{player.name}'. HasRigidbody={rb != null}");
        }
        else
        {
            Debug.Log("VanishWall: No GameObject with tag 'Player' found in the scene. Make sure your player has the 'Player' tag.");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"VanishWall: OnTriggerEnter with '{other.gameObject.name}' (tag={other.gameObject.tag})");
        if (other.CompareTag("Player"))
        {
            isMoving = true;
            Debug.Log("VanishWall: Trigger detected Player — starting movement.");
        }
    }

    // Fallback: if your wall is not a trigger but you still want collision-based activation
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"VanishWall: OnCollisionEnter with '{collision.gameObject.name}' (tag={collision.gameObject.tag})");
        if (collision.gameObject.CompareTag("Player"))
        {
            isMoving = true;
            Debug.Log("VanishWall: Collision detected Player — starting movement.");
        }
    }

    private void Update()
    {
        if (isMoving)
        {
            // Get current position
            Vector3 currentPos = transform.position;

            // Move left by decreasing X
            currentPos.x = Mathf.MoveTowards(currentPos.x, targetX, moveSpeed * Time.deltaTime);
            transform.position = currentPos;

            // Stop when we reach the target
            if (currentPos.x <= targetX)
            {
                isMoving = false;
            }
        }
    }
}
