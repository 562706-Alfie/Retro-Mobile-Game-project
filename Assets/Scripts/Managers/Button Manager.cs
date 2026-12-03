using TMPro;
using UnityEngine;

public class ButtonManager : GameManager
{
    public void Play()
    {
        //levelSelect.SetActive(true);
        //mainMenu.SetActive(false);
    }
    public void Exit()
    {
        Application.Quit();
    }

    public void PauseButton()
    {
        Time.timeScale = 0f;
    }
    public void UnPauseButton()
    {
        Time.timeScale = 1.0f;
    }
    public void GameOver()
    {
        PauseButton();
        gameOver.SetActive(true);
        pauseButton.SetActive(false);
    }
    public void ExitLevel()
    {
        Time.timeScale = 1.0f;
    }
}
