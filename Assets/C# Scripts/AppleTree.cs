using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AppleTree : MonoBehaviour
{
    [Header("Inscribed")]
    public GameObject applePrefab;
    public GameObject bombPrefab;
    public float speed = 1f;
    public float leftAndRightEdge = 24f;
    public float chanceToChangeDirections = 0.1f;
    public float appleDropDelay = 1f; 
    public float bombDropDelay = 5f;
    bool canDrop = true;
    // Start is called before the first frame update
    void Start()
    {
        // start dropping apples
        Invoke("DropApple", 2f); 
        Invoke("DropBomb", 4f);
    }

    void DropApple()
    {
        if (!canDrop)
        {
            return;
        }

        GameObject apple = Instantiate<GameObject>(applePrefab);
        apple.transform.position = transform.position;

        Invoke("DropApple", appleDropDelay);
    }

    void DropBomb()
    {
        if (bombPrefab == null || !canDrop)
        {
            return;
        }

        GameObject bomb = Instantiate<GameObject>(bombPrefab);
        bomb.transform.position = transform.position;

        Invoke("DropBomb", bombDropDelay);
    }

    // Update is called once per frame
    void Update()
    {
        if (!canDrop)
        {
            return;
        }
        // basic movement
        Vector3 pos = transform.position;
        pos.x += speed * Time.deltaTime;
        transform.position = pos;
        // changing direction
        if (pos.x < -leftAndRightEdge)
        {
            speed = Mathf.Abs(speed); // move right
        }
        else if (pos.x > leftAndRightEdge)
        {
            speed = -Mathf.Abs(speed); // move left
        }
    }

    void FixedUpdate()
    {
        if (!canDrop)
        {
            return;
        }
        // changing direction randomly
        if (Random.value < chanceToChangeDirections)
        {
            speed *= -1; // change direction
        }
    }

public void StopDropping()
    {
        canDrop = false;
        CancelInvoke("DropApple");
    }

}
