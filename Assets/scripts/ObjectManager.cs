using System;
// using System.Diagnostics;

using System.Collections.Generic;
using UnityEngine;

public class ObjectManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject starObject;
    private List<GameObject> starClones = new List<GameObject>();
    public LaneManager laneManager;
    public boat boatObject;
    public HPManager hPManager;
    Boolean[] touchTrue;
    int numOfStarArea;
    int difficulty ;
    int oneceIn;
    int countCurrentTimes;

    void Start()
    {
        setNewGame();
        touchTrue = new bool[20];
        for (int i = 0; i < touchTrue.Length; i++)
        {
            GameObject star = Instantiate(starObject);
            star.SetActive(false);
            starClones.Add(star);
        }
    }


    // Update is called once per frame
    void Update()
    {
        isCrash();
    }

    public void startGame()
    {
        randomPosition();
    }

    public void setNewGame()
    {
        numOfStarArea = 1;
        difficulty = 2;
        oneceIn = 1;
        countCurrentTimes = -1;


        // for (int i = 0; i < starClones.Count; i++)
        // {
        //     starClones[i].SetActive(false);
        // }
    
        foreach (GameObject star in starClones)
        {
            Destroy(star);
        }
        starClones.Clear();

        touchTrue = new bool[20];
        for (int i = 0; i < 20; i++)
        {
            GameObject star = Instantiate(starObject);
            star.SetActive(false);
            starClones.Add(star);
        }
    }

    // set the object except safty area
    public void randomPosition()
    {
        countCurrentTimes++;
        if (countCurrentTimes == oneceIn && numOfStarArea < 10)
        {
            numOfStarArea++;
            countCurrentTimes = 0;
        }
        if (boatObject.getScore() == 6)
        {
            oneceIn += 1;
        }

        Lane[] starPosition = laneManager.setRandomPosition(numOfStarArea, difficulty, boatObject.GetPositioX());

        for (int i = 0; i < starPosition.Length; i++)
        {
            Vector2 pos = new Vector2(starPosition[i].GetPositionX(), starPosition[i].GetPositionY());
            touchTrue[i] = true;
            starClones[i].transform.position = pos;
            starClones[i].SetActive(true);
        }

        // int countObject = 0;
        // for (float x = -50; x < 50; x+=(100/numOfSaftyArea)) {
        //     for (float y = -7.5f; y <= 7.6; y+=5) {
        //         for (int safAreaNum = countObject; safAreaNum < (numOfSaftyArea * difficulty); safAreaNum++) {
        //             if (saftyArea[safAreaNum].GetPositionX() == x) {
        //                 if (saftyArea[safAreaNum].GetPositionY() == y) {
        //                     touchTrue[countObject] = true;
        //                     starClones[countObject].transform.position = new Vector2(x,y);
        //                     starClones[countObject].SetActive(true);
        //                     countObject++;
        //                 }
        //             }
        //         }
        //     }
        // }
    }

    public Boolean isCrash()
    {
        if (!boatObject.getNowCrash())
        {
            float nowX = boatObject.GetPositioX();
            float nowY = boatObject.GetPositioY();

            for (int i = 0; i < touchTrue.Length; i++)
            {

                float CloneX = starClones[i].transform.position.x;
                float CloneY = starClones[i].transform.position.y;

                if (CloneX - 2 < nowX && nowX < CloneX + 2 && CloneY == nowY + 1 && touchTrue[i])
                {
                    touchTrue[i] = false;
                    hPManager.crash(true);
                    return true;
                }
            }
        }
        return false;
    }

    public Boolean getGameOver()
    {
        return hPManager.isGameOver();
    }

}
