using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallingPlatform : MonoBehaviour
{

    private TargetJoint2D tj;
    private BoxCollider2D bc;
    public float fallingTime;

    // Start is called before the first frame update
    void Start()
    {
        tj = GetComponent<TargetJoint2D>();
        bc = GetComponent<BoxCollider2D>();
    }

    void OnCollisionEnter2D(Collision2D collision) {
        if(collision.gameObject.tag == "Player") {
            Invoke("Falling", fallingTime);
        }
    }

    void OnTriggerEnter2D(Collider2D collider) {
        if(collider.gameObject.layer == 9) {
            Destroy(gameObject);
        }
    }

    void Falling() {
        tj.enabled = false;
        bc.isTrigger = true;
    }

}