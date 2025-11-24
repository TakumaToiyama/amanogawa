using UnityEngine;

public class ButtonScript : MonoBehaviour
{
  public GameObject startButton;
  public GameObject playAgainButton;

  public UIManager uIManager;
  public void Start()
  {
    playAgainButton.SetActive(false);
  }
  public void gameStart()
  {
    uIManager.uiChangeState(AmanogawaState.waitingStart);
    startButton.SetActive(false);
  }

  public void playAgain()
  {
    uIManager.playAgain();
    uIManager.setCount0();
    playAgainButton.SetActive(false);

  }

  public void setPlayAgainButton()
  {
    playAgainButton.SetActive(true);
  }
}
