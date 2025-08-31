using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    
public float speed;
    public float moveTime;
    private bool directionRight;
    private float timer;

    // Update is called once per frame
    void Update()
    {
        if(directionRight) {
            transform.Translate(Vector2.right * speed * Time.deltaTime);
        }
        else {
            transform.Translate(Vector2.left * speed * Time.deltaTime);
        }
        timer += Time.deltaTime;
        if(timer >= moveTime) {
            directionRight = !directionRight;
            timer = 0f;
        }
    }

    void OnCollisionEnter2D(Collision2D collision) {
        if(collision.gameObject.tag == "Player") {
            collision.gameObject.transform.parent = gameObject.transform;
        }
    }

    void OnCollisionExit2D(Collision2D collision) {
        if(collision.gameObject.tag == "Player") {
            collision.gameObject.transform.parent = null;
        }
    }

}