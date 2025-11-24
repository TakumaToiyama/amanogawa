using System;
using UnityEngine;

public class LaneManager : MonoBehaviour
{
    public Lane[] lane;

                int choice1 = 0;
                int choice2 = 0;
                int choice3 = 0;



    public Lane[] setRandomPosition(int numOfStarArea, int difficulty , float boatX) {
        lane = new Lane[numOfStarArea * difficulty];
        int index = 0; // lane配列の現在の位置
        int step = Mathf.RoundToInt(100f / numOfStarArea);
        
        for (int area = 0; area < numOfStarArea; area++)
        {
            float x;
            if (boatX > 79)
            {
                x = 50 - (area * step);
            }
            else
            {
                x = -50 + (area * step);
            }
            
            for (int d = 0; d < difficulty; d++)
            {
                float y = setRondomY(index, difficulty);
                lane[index] = new Lane(x, y);
                index++;
            }
        }


    return lane;
    }


    public float setRondomY(int countStarArea, int difficulty)
    {
        float randomY = 0;
        if (countStarArea < difficulty)
        {

            Boolean same;
            do
            {
                same = false;
                switch (UnityEngine.Random.Range(0, 4))
                {
                    case 1:
                        randomY = 7.5f;
                        break;
                    case 2:
                        randomY = -2.5f;
                        break;
                    case 3:
                        randomY = 2.5f;
                        break;
                    default:
                        randomY = -7.5f;
                        break;
                }

                for (int i = 0; i < countStarArea; i++)
                {
                    if (lane[i].GetPositionY() == randomY)
                    {
                        same = true;
                    }
                }
            } while (same);

        }
        else
        {
            float addFive;
            Boolean same;
            int loopCount = 0;
            do
            {
                same = false;
                addFive = 0;

                // Get ranodm number range 0 ~ 4 and add

                int randomNum = UnityEngine.Random.Range(0, 5);
                switch (randomNum)
                {
                    case 0:
                    case 1:
                        addFive = lane[countStarArea - difficulty].GetPositionY() + 5;
                        choice1++;
                        break;
                    case 2:
                    case 3:
                        addFive = lane[countStarArea - difficulty].GetPositionY() - 5;
                        choice2++;
                        break;
                    default:
                        addFive = lane[countStarArea - difficulty].GetPositionY();
                        choice3++;
                        break;
                }


                loopCount++;
                // if (loopCount > 1000)
                // {
                //     // Debug.LogError("infinite loop " + countStarArea);
                //     break;
                // }



                if (countStarArea > 0 && lane[countStarArea - 1].GetPositionY() == addFive)
                {
                    same = true;
                }
            } while ((addFive > 7.5f || addFive < -7.5f) || same);
            randomY = addFive;
        }

        return randomY;
    }
}