using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevel : MonoBehaviour
{
    
    void OnCollisionEnter2D(Collision2D collision) {
        if(collision.gameObject.tag == "Player") {
            collision.gameObject.GetComponent<SpriteRenderer>().color = new Color (1, 1, 1, 1);
            PlayerPrefs.SetString("hit", "n");
            PlayerPrefs.Save();
            collision.gameObject.GetComponent<Animator>().SetTrigger("disappears");
        }
        Invoke("LoadNextLevel", 0.7f);
    }

    void LoadNextLevel() {
        int nextLevel = SceneManager.GetActiveScene().buildIndex + 1;
        SceneManager.LoadScene(nextLevel);
    }

}