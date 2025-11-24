using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class ScoreManager : MonoBehaviour
{
    public TMP_Text tMP_Text;
    private int score;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        uppdateScore();
    }

    public void activeScore(Boolean active)
    {
        tMP_Text.enabled = active;
    }

    public void uppdateScore()
    {
        tMP_Text.text = "Score: " + score;
    }

    public void showScore()
    {
        tMP_Text.text = "Score: " + score;
    }

    public void hideScore(Boolean active)
    {
        gameObject.SetActive(active);
    }

    public void addScore()
    {
        score++;
    }
    public int getScore()
    {
        return score;
    }


    //reset score
    public void playAgain()
    {
        score = 0;
    }
}
