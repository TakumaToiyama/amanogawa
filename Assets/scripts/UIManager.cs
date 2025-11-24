using System;
using TMPro;
using System.Collections;
using UnityEngine;

    public enum AmanogawaState {
        titleScreen, // UI, title, startButton, log, howToPlay
        waitingStart, // waiting start
        play, // game play follow to boat object
        gameOver // game over

    }
public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    void Awake()
    {
        Instance = this;
    }

    public AmanogawaState currentState;
    public ScoreManager scoreManager;
    public CountDownManager countDownManager;
    public camera cameraObj;
    public boat boat;
    public ButtonScript buttonScript;
    public HPManager hPManager;
    public ObjectManager objectManager;
    public TMP_Text GAMEOVER;
    public TMP_Text speedUP;
    int HPOnceIn = 2;
    int HPCountCurrentTimes = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        uiChangeState(AmanogawaState.titleScreen);
    }

    // Update is called once per frame
    void Update()
    {
        switch (currentState)
        {
            case AmanogawaState.titleScreen:
                scoreManager.activeScore(false);
                countDownManager.activeTimer(false);
                hPManager.activeHP(false);
                GAMEOVER.enabled = false;
                speedUP.enabled = false;
                break;
            case AmanogawaState.waitingStart:
                gameStartReady();
                break;
            case AmanogawaState.play:
                // isGameOver();
                break;
            case AmanogawaState.gameOver:
                countDownManager.activeTimer(false);
                GAMEOVER.enabled = true;
                break;
        }
    }

    public void uiChangeState(AmanogawaState newState)
    {
        if (currentState == newState) return;
        exitState(currentState);
        currentState = newState;
        enterState(currentState);
    }

    public void enterState(AmanogawaState state)
    {
        switch (state)
        {
            case AmanogawaState.waitingStart:
                boat.startReady();
                changeStrategy();
                break;
            case AmanogawaState.play:
                // changePlay();
                break;
            case AmanogawaState.gameOver:
                buttonScript.setPlayAgainButton();
                cameraObj.changeStatus(cameraStatus.gameover);
                break;
        }
    }

    public void exitState(AmanogawaState state)
    {
        switch (state)
        {
            case AmanogawaState.gameOver:
                break;
        }
    }

    public void speedUpMessage(Boolean up)
    {
        RectTransform rectTransform = speedUP.GetComponent<RectTransform>();
        if (boat.GetPositioX() < 0)
        {
            rectTransform.anchoredPosition = new Vector2(-300, 75);
        }
        else
        {
            rectTransform.anchoredPosition = new Vector2(300, 75);
        }
        StartCoroutine(EnterMovingAfterDelay(up));
    }
    private IEnumerator EnterMovingAfterDelay(Boolean up)
    {
        if (up)
        {
            speedUP.text = "SPEED UP!";
            for (int i = 0; i < 2; i++)
            {
                speedUP.enabled = true;
                yield return new WaitForSeconds(0.3f);
                speedUP.enabled = false;
                yield return new WaitForSeconds(0.2f);
            }
        }
        else
        {
            speedUP.text = "UP IN " + (boat.getOnceIn() - boat.getCountCurrentTimes());
            speedUP.enabled = true;
            yield return new WaitForSeconds(2f);
            speedUP.enabled = false;
        }
    }

    public void gameStartReady()
    {
        scoreManager.activeScore(true);
        countDownManager.activeTimer(true);
        hPManager.activeHP(true);

        if (countDownManager.getGoRun())
        {
            uiChangeState(AmanogawaState.play);
            boat.changeState(boatState.moving);
        }
    }

    public void changeStrategy()
    {
        countDownManager.changeState(countDownState.strategy);
        cameraObj.changeStatus(cameraStatus.strategy);
    }

    public void changePlay()
    {
        countDownManager.changeState(countDownState.play);
        cameraObj.changeStatus(cameraStatus.play);
    }

    public void addScore()
    {
        scoreManager.addScore();

        HPCountCurrentTimes++;
        if (HPCountCurrentTimes == HPOnceIn)
        {
            HPCountCurrentTimes = 0;
            hPManager.addHP();
        }
    }

    public int getScore()
    {
        return scoreManager.getScore();
    }

    public Boolean getGoRun()
    {
        return countDownManager.getGoRun();
    }
    public void cameraHomePosition()
    {
        cameraObj.homePosition();
    }

    public void setGoRunFalse()
    {
        countDownManager.setGoRun();
    }

    public Boolean getCount0()
    {
        return countDownManager.getCount0();
    }

    public void setCount0()
    {
        countDownManager.setCount0();
    }

    public void playAgain()
    {
        GAMEOVER.enabled = false;

        objectManager.setNewGame();
        boat.playAgain();
        uiChangeState(AmanogawaState.waitingStart);
        countDownManager.playAgain();
        scoreManager.playAgain();
        hPManager.setHP();
        HPCountCurrentTimes = 0;
        cameraObj.changeStatus(cameraStatus.strategy);
    }
    // crash hp--
    public void crash()
    {
        changeStrategy();
    }

    public void gameOver()
    {

        if (hPManager.isGameOver())
        {
            uiChangeState(AmanogawaState.gameOver);
        }
    }

    public Boolean getGameOver()
    {
        return hPManager.isGameOver();
    }

}