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
    public void ClickSFX()
    {
        audioManager.PlaySound(9);
    }
    public void BackSFX()
    {
        audioManager.PlaySound(10);
    }
    public void HoverSFX()
    {
        audioManager.PlaySound(11);
    }
}
