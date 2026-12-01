using UnityEngine;

public class Mainmenu : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject instructionsPanel;
    public GameObject creditsPanel;

    // PLAY
    public void PlayGame()
    {
        mainMenuPanel.SetActive(false);
    }

    // OPEN INSTRUCTIONS
    public void OpenInstructions()
    {
        mainMenuPanel.SetActive(false);
        instructionsPanel.SetActive(true);
    }

    // CLOSE INSTRUCTIONS (X BUTTON)
    public void CloseInstructions()
    {
        instructionsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    // OPEN CREDITS
    public void OpenCredits()
    {
        mainMenuPanel.SetActive(false);
        creditsPanel.SetActive(true);
    }

    // CLOSE CREDITS (X BUTTON)
    public void CloseCredits()
    {
        creditsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    // QUIT
    public void QuitGame()
    {
        Application.Quit();
    }
}