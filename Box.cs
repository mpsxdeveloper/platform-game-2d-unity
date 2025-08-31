using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Box : MonoBehaviour
{

    public float jumpForce;
    public bool isUp;
    public Animator anim;
    public GameObject effect;
    private GameObject tempObj;
    private int times = 10;

    // Update is called once per frame
    void Update()
    {
        if(times == 0) {
            tempObj = Instantiate(effect, transform.position, transform.rotation);
            Destroy(transform.parent.gameObject);
            Destroy(tempObj, 0.5f);
        }
    }

    void OnCollisionEnter2D(Collision2D collision) {
        if(collision.gameObject.tag == "Player") {
            anim.SetTrigger("hit");
            times--;
            float extra = 0f;
            if(times == 0) {
                extra = 10f;
            }
            if(isUp) {
                collision.gameObject.GetComponent<Rigidbody2D>().AddForce(new Vector2(0f, jumpForce + extra), ForceMode2D.Impulse);
            }
            else {
                collision.gameObject.GetComponent<Rigidbody2D>().AddForce(new Vector2(0f, -jumpForce - extra), ForceMode2D.Impulse);
            }
        }
    }

}