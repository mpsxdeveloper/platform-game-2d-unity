using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fire : MonoBehaviour
{

    private float timer;
    private Animator anim;
    public BoxCollider2D box;

    // Start is called before the first frame update
    void Start()
    {
        anim = gameObject.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if(timer >= 3f) {
            timer = 0;
            anim.SetTrigger("fires");
        }
        if(anim.GetCurrentAnimatorStateInfo(0).IsName("Fire_On")) {
            box.size = new Vector3(box.size.x, 0.25f);
        }
        else {
            box.size = new Vector3(box.size.x, 0.01f);
        }
    }

}