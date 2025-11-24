using UnityEngine;
using TMPro;
using System;

public enum countDownState {
    idle,
    play,
    strategy
}
public class CountDownManager : MonoBehaviour
{
     countDownState currentState;
     float countDown = 0;
    public TMP_Text countDownText;
     Boolean goRun = false;
     Boolean count0 = false;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        changeState(countDownState.idle);
    }

    // Update is called once per frame
    void Update()
    {
        
        switch (currentState)
        {
            case countDownState.idle:
                break;
            case countDownState.play:
                countDownText.enabled = false;
                break;
            case countDownState.strategy:
                strategyTimer();
                break;
        }
    }


    public void changeState(countDownState newState)
    {
        
        if (newState == currentState) return;
        currentState = newState;
        enterState(currentState);
    }
    void enterState(countDownState state)
    {
        switch (state)
        {
            case countDownState.play:
                break;
            case countDownState.strategy:
                countDownText.enabled = true;
                setStrategyTimer();
                setGoRun();
                break;
        }
    }

    public void activeTimer(Boolean active)
    {
        countDownText.enabled = active;
    }

    public void strategyTimer()
    {
        countDown -= Time.deltaTime;
        countDownText.text = countDown.ToString("f1") ;
        if (countDown <= 0)
        {
            countDownText.enabled = false;
            goRun = true;
            changeState(countDownState.play);
            // setCountDown(boat.getRefSpeed());
        }
    }

    public void setStrategyTimer()
    {
        countDown = 3;
    }
    public void setGoRun()
    {
        goRun = false;
    }

    public Boolean getGoRun()
    {
        return goRun;
    }

    public float getCountDown()
    {
        return countDown;
    }

    public Boolean getCount0()
    {
        return count0;
    }

    public void setCount0()
    {
        count0 = false;
    }

    public void playAgain()
    {
        setStrategyTimer();
        // countDownText.enabled = true;
        changeState(countDownState.strategy);
    }
}