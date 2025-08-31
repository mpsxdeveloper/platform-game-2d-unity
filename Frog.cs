using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Frog : MonoBehaviour
{

    private Rigidbody2D rb;
    private Animator anim;
    public BoxCollider2D bc;
    public CircleCollider2D cc;
    public float speed;
    public Transform rightCol;
    public Transform leftCol;
    public Transform headPoint;
    private bool colliding;
    public LayerMask layer;
    private bool hasCollided = false;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.velocity = new Vector2(speed, rb.velocity.y);
        colliding = Physics2D.Linecast(rightCol.position, leftCol.position, layer);
        if(colliding) {
            transform.localScale = new Vector2(transform.localScale.x * -1, transform.localScale.y);
            speed *= -1;
        }
    }

    void OnCollisionEnter2D(Collision2D collision) {
        if(collision.gameObject.tag == "Player" && !hasCollided) {
            hasCollided = true;
            float height = collision.contacts[0].point.y - headPoint.position.y;
            if(height > 0f) {
                collision.gameObject.GetComponent<Rigidbody2D>().AddForce(Vector2.up * 15, ForceMode2D.Impulse);
                speed = 0f;
                anim.SetTrigger("hit");
                bc.enabled = false;
                cc.enabled = false;            
                rb.bodyType = RigidbodyType2D.Kinematic;
                Destroy(gameObject, 0.35f);
            }
            else {                
                if(PlayerPrefs.GetString("hit") == "n") {
                    collision.gameObject.GetComponent<SpriteRenderer>().color = new Color (1, 0, 0, 1);
                    PlayerPrefs.SetString("hit", "y");
                    PlayerPrefs.Save();
                    collision.gameObject.GetComponent<Rigidbody2D>().AddForce(Vector2.up * 10, ForceMode2D.Impulse);
                    Destroy(gameObject);
                }
                else {
                    PlayerPrefs.SetInt("lives", PlayerPrefs.GetInt("lives") - 1);                    
                    Destroy(collision.gameObject);
                    PlayerPrefs.SetString("hit", "n");
                    PlayerPrefs.Save();
                    if(PlayerPrefs.GetInt("lives") > 0) {
                        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                    }
                    else {
                        SceneManager.LoadScene("GameOver");
                    }                                  
                }
            }
        }
    }

}