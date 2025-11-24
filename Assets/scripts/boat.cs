using System;
using System.Collections;
using UnityEngine;

    public enum boatState {
        idle, // waiting start
        moving, // moving constant speed
        crash,
        waitNextRound, // waiting when countdown is 0
        gameOver // twice if countdown is 0 but boat doesnt touch wall 
    }

public class boat : MonoBehaviour
{
    public boatState currentState;
    public GameObject boatPrefab;
    private GameObject currentBoat;
    // float refSpeed = 0.2f; // reference speed
    float refSpeed = 0.2f;
    float speed;
    // public camera cameraObj;
    private Vector3 currentPosition;
    public ObjectManager objectManager;
    public UIManager uiManager;
    Boolean nowCrash = false;
    Animator animator;
    int oneceIn = 1;
    int countCurrentTimes = 0;
    float speedUp = 0.1f;



    void Start()
    {
        // start position
        currentBoat = Instantiate(boatPrefab, new Vector3(-79, (float)-3.5, 0), Quaternion.identity);
        currentBoat.SetActive(false);
        animator = currentBoat.GetComponent<Animator>();

        animator.keepAnimatorStateOnDisable = true;
        changeState(boatState.idle);
    }

    // Update is called once per frame
    void Update()
    {
        keyPress();
        animator.SetBool("rightOrLeftBool", currentBoat.transform.position.x < 0);

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (stateInfo.normalizedTime >= 1.0f && (stateInfo.IsName("GameOver_right") || stateInfo.IsName("GameOver_left")))
        {
            speed = 0;
            changeState(boatState.gameOver);
            uiManager.gameOver();
        }


        if (UIManager.Instance.currentState != AmanogawaState.play)
        {
            return;
        }


        switch (currentState)
        {
            case boatState.idle:
                idle();
                break;
            case boatState.moving:
                move();
                if (stateInfo.normalizedTime >= 1.0f && (stateInfo.IsName("just_crash_right") || stateInfo.IsName("just_crash_left")))
                {
                    changeState(boatState.crash);
                }
                break;
            case boatState.crash:
                crash();
                break;
            case boatState.waitNextRound:
                readyNextRound();
                break;
            case boatState.gameOver:
                break;
        }

        currentPosition = currentBoat.transform.position;
    }//end of main

    public void changeState(boatState newState)
    {
        if (currentState == newState && currentState == boatState.gameOver) return;

        exitState(currentState);
        currentState = newState;
        enterState(currentState);
    }

    public void enterState(boatState state)
    {
        switch (state)
        {
            case boatState.moving:
                uiManager.changePlay();
                animator.SetBool("GoRun", true);
                StartCoroutine(EnterMovingAfterDelay(0.2f));
                break;
            case boatState.crash:
                uiManager.crash();
                break;
            case boatState.waitNextRound:
                uiManager.changeStrategy();
                break;
            case boatState.gameOver:
                break;
        }
    }
    private IEnumerator EnterMovingAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        speed = refSpeed; // initialize speed
        nowCrash = false;
    }

    void exitState(boatState state)
    {
        switch (state)
        {
            case boatState.crash:
                animator.SetBool("endRepareBool", true);
                break;
        }
    }

    public void idle()
    {
    }

    // moving boat at a constant speed
    public void move()
    {
        animator.SetBool("nextRound", false);
        currentBoat.transform.position += Vector3.right * speed * Time.deltaTime * 60;
        isTouch();

        if (objectManager.isCrash())
        {
            if (objectManager.getGameOver())
            {
                gameOVerAnimation();
                return;
            }
            nowCrash = true;
            setSpeedCrash();
            crashAnimation();
        }
    }

    public void crash()
    {
        currentBoat.transform.position += Vector3.right * speed * Time.deltaTime * 60;
        if (uiManager.getGoRun())
        {
            changeState(boatState.moving);
        }
    }

    public void isTouch()
    {
        if ((currentBoat.transform.position.x >= 79 && speed > 0) || (currentBoat.transform.position.x <= -79 && speed < 0))
        {
            if (!uiManager.getGameOver())
            {
                uiManager.setGoRunFalse();
                uiManager.addScore();

                changeSpeed();
                changeState(boatState.waitNextRound);
            }
            else
            {
                speed = 0;
            }
        }
    }

    public void keyPress()
    {
        float x = currentBoat.transform.position.x;
        if (Input.GetKeyDown(KeyCode.UpArrow) && currentBoat.transform.position.y < 6.5f)
        {
            currentBoat.transform.Translate(Vector3.up * 5);

        }
        if (Input.GetKeyDown(KeyCode.DownArrow) && currentBoat.transform.position.y > -7.5f)
        {
            currentBoat.transform.Translate(Vector3.down * 5);
        }
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            currentBoat.transform.position = new Vector3(x, 6.5f, 0);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            currentBoat.transform.position = new Vector3(x, 1.5f, 0);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            currentBoat.transform.position = new Vector3(x, -3.5f, 0);
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            currentBoat.transform.position = new Vector3(x, -8.5f, 0);
        }
            }


    public void setSpeedCrash()
    {

        if (speed > 0)
        {
            speed = 0.02f;
        }
        else
        {
            speed = -0.02f;
        }
    }

    public void startReady()
    {
        currentBoat.SetActive(true);
        objectManager.startGame();
    }
    public void readyNextRound()
    {
        animator.SetBool("nextRound", true);
        animator.SetBool("GoRun", false);
        uiManager.uiChangeState(AmanogawaState.waitingStart);
        keyPress();
        if (speed != 0)
        {
            refSpeed = -refSpeed;
        }


        // if boat touch wall && cowntDown isnt 0, boat speed will 0
        if (uiManager.getGoRun())
        {
            uiManager.changePlay();
            changeState(boatState.moving);
        }
        else
        {
            speed = 0;
        }
    }

    public void changeSpeed()
    {
        countCurrentTimes++;
        uiManager.speedUpMessage(countCurrentTimes == oneceIn);
        if (countCurrentTimes == oneceIn)
        {
            if (refSpeed > 0)
            {
                refSpeed += 0.05f;
            }
            else
            {
                refSpeed -= 0.05f;
            }
            countCurrentTimes = 0;
        }

        if (uiManager.getScore() == 6)
        {
            oneceIn += 1;
            speedUp /= 2;
        }

        if (uiManager.getScore() == 10)
        {
            speedUp /= 2;
        }


        if (uiManager.getScore() % 10 == 0)
        {
            oneceIn += 2;
            speedUp /= 2;
        }

    }


    // helper methods
    public float getSpeed()
    {
        return speed;
    }
    public float GetPositioX()
    {
        return currentBoat.transform.position.x;
    }
    public float GetPositioY()
    {
        return currentBoat.transform.position.y;
    }

    public float getRefSpeed()
    {
        return refSpeed;
    }
    public int getScore()
    {
        return uiManager.getScore();
    }
    public Boolean getNowCrash()
    {
        return nowCrash;
    }

    public int getOnceIn()
    {
        return oneceIn;
    }

    public int getCountCurrentTimes()
    {
        return countCurrentTimes;
    }


    // set default location
    // change state
    public void playAgain()
    {
        if (currentBoat != null)
        {
            Destroy(currentBoat);
        }
        currentBoat = Instantiate(boatPrefab, new Vector3(-79, -3.5f, 0), Quaternion.identity);
        animator = currentBoat.GetComponent<Animator>();
        animator.keepAnimatorStateOnDisable = true;

        refSpeed = 0.2f;
        oneceIn = 1;
        countCurrentTimes = 0;
        changeState(boatState.idle);

        animator.SetBool("nextRound", true);
    }

    // Animation
    public void idleAnimation()
    {
        animator.SetBool("endRepareBool", true);
        animator.SetBool("GoRun", false);
        animator.SetBool("rightOrLeftBool", currentBoat.transform.position.x < 0);
        animator.SetBool("nextRound", false);
    }

    public void crashAnimation()
    {
        animator.SetTrigger("trigCrash");
        animator.SetBool("endRepareBool", false);
    }

    public void gameOVerAnimation()
    {
        nowCrash = false;
        animator.SetTrigger("gameOver");
    }
    

}