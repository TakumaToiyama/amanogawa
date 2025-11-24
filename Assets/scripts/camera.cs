using UnityEngine;

public enum cameraStatus
{
    idle,
    strategy,
    play,
    gameover

    }
public class camera : MonoBehaviour
{
    cameraStatus currentStatus;
    public boat boat;
    float cameraSpeed = 0;


    void Start()
    {
        changeStatus(cameraStatus.idle);
        Camera.main.orthographicSize = 11f;
        Camera.main.transform.position = new Vector3(-14.4f,47.7f,-12);
    }

    void Update()
    {
        
        switch (currentStatus)
        {
            case cameraStatus.play:
                cameraMoving();
                break;
        }
    }
    public void changeStatus(cameraStatus newStatus) {
        
        if (currentStatus == newStatus) return;
        exitState(currentStatus);
        currentStatus = newStatus;
        enterState(currentStatus);
    }

    void enterState(cameraStatus state) {
        switch (state)
        {
            case cameraStatus.strategy:
                strategyPosition();
                break;
            case cameraStatus.play:
                homePosition();
                break;
            case cameraStatus.gameover:
                gameOver();
                break;
        }
    }

    void exitState(cameraStatus state) {
        switch(state) {
            case cameraStatus.strategy:
                break;
        }
    }

    public void cameraMoving() {
        getSpeed();
        transform.position += Vector3.right * cameraSpeed * Time.deltaTime * 60;
    }

    public void strategyPosition()
    {
        if (boat.GetPositioX() >= 79)
        {
            Camera.main.orthographicSize = 35f;
            Camera.main.transform.position = new Vector3(19f, 4.5f, -12);
        }
        else if (boat.GetPositioX() <= -79)
        {
            Camera.main.orthographicSize = 35;
            Camera.main.transform.position = new Vector3(-19.5f, 4.5f, -12);
        }
        else if (boat.getRefSpeed() > 0)
        {
            Camera.main.orthographicSize = 30f;
            Camera.main.transform.position = new Vector3(-5, 0, -12);
        }
        else if (boat.getRefSpeed() < 0)
        {
            Camera.main.orthographicSize = 30f;
            Camera.main.transform.position = new Vector3(5, 0, -12);
        }
        
    }
    public void homePosition() {
        Camera.main.orthographicSize = 15f;
        Camera.main.transform.position = new Vector3(boat.GetPositioX(),0,-12);
        changeStatus(cameraStatus.play);
    }

    public void gameOver()
    {
        Camera.main.orthographicSize = 15f;
        Camera.main.transform.position = new Vector3(30,31,-12);
    }

    public void getSpeed()
    {
        cameraSpeed = boat.getSpeed();
    }

    public void getBoatPosition() {

    }
}