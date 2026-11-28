using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    public void StartGame()
    {
        GameManager.Instance.StartGame();
        gameObject.SetActive(false);
    }

    public void LeaveGame()
    {
        Application.Quit();
    }

    public void OpenMainMenu()
    {
        gameObject.SetActive(true);
    }
}
