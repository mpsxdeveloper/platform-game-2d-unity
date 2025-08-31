using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{

    public float Speed;
    private Rigidbody2D rig;
    private Animator anim;
    private bool canMove = true;
    public float JumpForce;
    public bool isJumping;
    private int lives;
    private bool playerWasHit = false;
    private bool tookDamage = false;

    // Start is called before the first frame update
    void Start()
    {
        rig = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        if(PlayerPrefs.GetString("hit") == "y") {
            gameObject.GetComponent<SpriteRenderer>().color = new Color (1, 1, 1, 1);
        }
        else {
            gameObject.GetComponent<SpriteRenderer>().color = new Color (1, 1, 1, 1);
        }
        anim.SetTrigger("appears");
        lives = PlayerPrefs.GetInt("lives");
        PlayerPrefs.SetString("hit", "n");
        PlayerPrefs.Save();
        tookDamage = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(canMove) {
            Move();
            Jump();
        }
    }

    void OnCollisionEnter2D(Collision2D collision) {
        if(collision.gameObject.layer == 8) {
            isJumping = false;
            tookDamage = false;
            anim.SetBool("jump", false);
            canMove = true;     
        }
        if(collision.gameObject.layer == 10) {
            isJumping = true;
            anim.SetBool("jump", false);
            anim.SetBool("walk", false);
        }
        if((collision.gameObject.tag == "Spike_Tag" || collision.gameObject.tag == "Saw_Tag") && !playerWasHit) {
            gameObject.GetComponent<Rigidbody2D>().AddForce(Vector2.up * 15, ForceMode2D.Impulse);
            setPlayerWasHit();                      
        }
        else if((collision.gameObject.tag == "Spike_Tag" || collision.gameObject.tag == "Saw_Tag") && playerWasHit) {
            setPlayerWasHitTwice();
        }
        if(collision.gameObject.tag == "Fire_Tag") {
            if(PlayerPrefs.GetString("hit") == "n") {
                stopMovePlayer();
                tookDamage = true;
                setPlayerWasHit();
            }
            else {                
                tookDamage = false;
                stopMovePlayer();
                setPlayerWasHitTwice();
            }
        }
        if(collision.gameObject.layer == 9) {
            setPlayerWasHitTwice();
        }
    }

    void setPlayerWasHit() {
        canMove = false;
        gameObject.GetComponent<Rigidbody2D>().AddForce(Vector2.up * 8, ForceMode2D.Impulse);
        playerWasHit = true;
        PlayerPrefs.SetString("hit", "y");
        PlayerPrefs.Save();
        gameObject.GetComponent<SpriteRenderer>().color = new Color (1, 0, 0, 1);
    }

    void setPlayerWasHitTwice() {
        playerWasHit = false;
        lives--;
        PlayerPrefs.SetInt("lives", lives);
        PlayerPrefs.SetString("hit", "y");
        PlayerPrefs.Save();
        if(lives > 0) {
            playerWasHit = false;
            PlayerPrefs.Save();
            canMove = false;
            Invoke("restartPosition", 0f);
        }
        else {
            SceneManager.LoadScene("GameOver");
        }
    }

    void stopMovePlayer() {
        anim.SetBool("jump", false);
        anim.SetBool("walk", false);
        Invoke("setPlayerCanMove", 0.5f);
    }

    void restartPosition() {
        PlayerPrefs.SetString("hit", "n");
        tookDamage = false;        
        gameObject.transform.position = new Vector3(-9.18f, -2.51f, 0f);
        gameObject.GetComponent<SpriteRenderer>().color = new Color (1, 1, 1, 1);
        anim.SetTrigger("appears");
        stopMovePlayer();
        Invoke("setPlayerCanMove", 0.5f);
        GameController.instance.UpdateLivesText();
    }

    void setPlayerCanMove() {
        canMove = true;
    }

    void OnCollisionExit2D(Collision2D collision) {
        if(collision.gameObject.layer == 8) {
            isJumping = true;
        }
    }

    void OnTriggerStay2D(Collider2D collider) {
        if(collider.gameObject.layer == 12) {
            isJumping = true;
        }
    }

    public void Move() {
        float movement = Input.GetAxis("Horizontal");
        rig.velocity = new Vector2(movement * Speed, rig.velocity.y);
        if(movement > 0f) {
            anim.SetBool("walk", true);
            transform.eulerAngles = new Vector3(0f, 0f, 0f);
        }
        else if(movement < 0f) {
            anim.SetBool("walk", true);
            transform.eulerAngles = new Vector3(0f, 180f, 0f);
        }
        else {
            anim.SetBool("walk", false);
        }        
    }

    public void Jump() {
        if(Input.GetButtonDown("Jump") && !isJumping) {
            rig.AddForce(new Vector2(0f, JumpForce), ForceMode2D.Impulse);
            anim.SetBool("jump", true);
        }
    }

}