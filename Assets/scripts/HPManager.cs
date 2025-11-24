using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class HPManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public enum hpManagerState
    {
        idle,
        play,
        gameOver
    }
    int HP;
    public TMP_Text hpText;
    hpManagerState currentState;
    Boolean activeLife = false;
    public Image Live1;
    public Image Live2;
    public Image Live3;
    public Image noLive1;
    public Image noLive2;
    public Image noLive3;

    void Start()
    {
        setHP();
        Live1.enabled = false;
        Live2.enabled = false;
        Live3.enabled = false;  
    }

    // Update is called once per frame
    void Update()
    {
        switch (currentState)
        {
            case hpManagerState.idle:
                break;
            case hpManagerState.play:
                break;
            case hpManagerState.gameOver:
                break;
        }
        if (activeLife)
        {
            livesImage();
        }
        hpText.text = "LIVES";
    }
    public void changeState(hpManagerState newState)
    {
        if (newState == currentState) return;

        currentState = newState;
        enterState(currentState);
    }

    void enterState(hpManagerState state)
    {
        switch (state)
        {
            case hpManagerState.play:
                break;
        }
    }

    public void livesImage()
    {
        switch (HP)
        {
            case 0:
                Live1.enabled = false;
                Live2.enabled = false;
                Live3.enabled = false;
                break;
            case 1:
                Live1.enabled = true;
                Live2.enabled = false;
                Live3.enabled = false;
                break;
            case 2:
                Live1.enabled = true;
                Live2.enabled = true;
                Live3.enabled = false;
                break;
            case 3:
                Live1.enabled = true;
                Live2.enabled = true;
                Live3.enabled = true;
                break;

        }
    }

    public void activeHP(Boolean active)
    {
        hpText.enabled = active;
        noLive1.enabled = active;
        noLive2.enabled = active;
        noLive3.enabled = active;
        activeLife = active;
    }


    public void crash(Boolean isCrash)
    {
        if (isCrash && HP > 0)
        {
            HP--;
        }
    }

    public void addHP()
    {
        if (HP < 3 && HP != 0)
        {
            HP++;
        }
    }

    public Boolean isGameOver()
    {
        return HP <= 0;
    }

    public void setHP()
    {
        HP = 1;
    }
}
