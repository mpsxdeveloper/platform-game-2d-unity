using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{

    public int totalScore;
    public int totalLives;
    public int totalApples;
    public int totalBananas;
    public int totalMelons;
    public int totalOranges;
    public int totalPineapples;
    public Text livesText;
    public Text levelText;
    public Text scoreText;
    public Text appleText;
    public Text bananaText;
    public Text melonText;
    public Text orangeText;
    public Text pineapplesText;
    public static GameController instance;

    // Start is called before the first frame update
    void Start()
    {
        instance = this;
        totalLives = PlayerPrefs.GetInt("lives");
        totalScore = PlayerPrefs.GetInt("score");
        totalApples = PlayerPrefs.GetInt("apples");
        totalBananas = PlayerPrefs.GetInt("bananas");
        totalMelons = PlayerPrefs.GetInt("melons");
        totalOranges = PlayerPrefs.GetInt("oranges");
        totalPineapples = PlayerPrefs.GetInt("pineapples");
        scoreText.text = PlayerPrefs.GetInt("score").ToString("0000000");
        appleText.text = PlayerPrefs.GetInt("apples").ToString("000");
        bananaText.text = PlayerPrefs.GetInt("bananas").ToString("000");
        melonText.text = PlayerPrefs.GetInt("melons").ToString("000");
        orangeText.text = PlayerPrefs.GetInt("oranges").ToString("000");
        pineapplesText.text = PlayerPrefs.GetInt("pineapples").ToString("000");
        livesText.text = "x " + PlayerPrefs.GetInt("lives").ToString("00");
        levelText.text = "Level: " + SceneManager.GetActiveScene().buildIndex.ToString();
    }

    public void UpdateScoreText() {
        scoreText.text = PlayerPrefs.GetInt("score").ToString("0000000");
    }

    public void UpdateLivesText() {
        livesText.text = "x " + PlayerPrefs.GetInt("lives").ToString("00");
    }

    public void StartGame() {
        SceneManager.LoadScene("Level_1");
    }

    public void RestartGame(string level) {
        if(level == "" || level == null) {
            level = SceneManager.GetActiveScene().name;
        }
        SceneManager.LoadScene(level);
    }

    public void UpdateTotalFruits(string fruitName) {        
        switch(fruitName) {
            case "apple":
                totalApples++;
                PlayerPrefs.SetInt("apples", totalApples);
                PlayerPrefs.Save();
                appleText.text = PlayerPrefs.GetInt("apples").ToString("000");
            break;
            case "banana":
                totalBananas++;
                PlayerPrefs.SetInt("bananas", totalBananas);
                PlayerPrefs.Save();
                bananaText.text = PlayerPrefs.GetInt("bananas").ToString("000");
            break;
            case "melon":
                totalMelons++;
                PlayerPrefs.SetInt("melons", totalMelons);
                PlayerPrefs.Save();
                melonText.text = PlayerPrefs.GetInt("melons").ToString("000");
            break;
            case "orange":
                totalOranges++;
                PlayerPrefs.SetInt("oranges", totalOranges);
                PlayerPrefs.Save();
                orangeText.text = PlayerPrefs.GetInt("oranges").ToString("000");
            break;
            case "pineapple":
                totalPineapples++;
                PlayerPrefs.SetInt("pineapples", totalPineapples);
                PlayerPrefs.Save();
                pineapplesText.text = PlayerPrefs.GetInt("pineapples").ToString("000");
            break;
        }
    }

}