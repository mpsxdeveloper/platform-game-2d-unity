using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameClear : MonoBehaviour
{
    public TMP_Text textmeshPro;

    // Start is called before the first frame update
    void Start()
    {
        GameObject textMeshPro = GameObject.Find("BadEnding");        
        int totalApples = PlayerPrefs.GetInt("apples");
        int totalBananas = PlayerPrefs.GetInt("bananas");
        int totalMelons = PlayerPrefs.GetInt("melons");
        int totalOranges = PlayerPrefs.GetInt("oranges");
        int totalPineapples = PlayerPrefs.GetInt("pineapples");        
        if(totalApples >= 75 && totalBananas >= 75 && totalMelons >= 75 && totalOranges >= 75 && totalPineapples >= 75) {
            textmeshPro.color = new Color(0, 255, 0);
            textmeshPro.SetText("You have collected all the fruits! Thank you so much!");
        }
    }

}