using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Preferences : MonoBehaviour
{
    
    // Start is called before the first frame update
    void Start()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.SetInt("lives", 3);        
        PlayerPrefs.SetString("hit", "n");
        PlayerPrefs.SetInt("score", 0);
        PlayerPrefs.SetInt("apples", 0);
        PlayerPrefs.SetInt("bananas", 0);
        PlayerPrefs.SetInt("melons", 0);
        PlayerPrefs.SetInt("oranges", 0);
        PlayerPrefs.SetInt("pineapples", 0);
        PlayerPrefs.Save();
    }

}