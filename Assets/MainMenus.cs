
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject tutorialPanel;
    public GameObject creditsPanel;

    [Header("Buttons")]
    public Button playButton;
    public Button tutorialButton;
    public Button creditsButton;
    public Button tutorialBackButton;
    public Button creditsBackButton;
    public Button exitButton;

    [Header("Scene")]
    public string gameSceneName = "GameScene";

    private void Start()
    {
        ShowMainMenu();

        playButton.onClick.AddListener(PlayGame);
        tutorialButton.onClick.AddListener(ShowTutorial);
        creditsButton.onClick.AddListener(ShowCredits);

        tutorialBackButton.onClick.AddListener(ShowMainMenu);
        creditsBackButton.onClick.AddListener(ShowMainMenu);

        if (exitButton != null)
            exitButton.onClick.AddListener(ExitGame);
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        tutorialPanel.SetActive(false);
        creditsPanel.SetActive(false);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void ShowTutorial()
    {
        mainMenuPanel.SetActive(false);
        tutorialPanel.SetActive(true);
        creditsPanel.SetActive(false);
    }

    public void ShowCredits()
    {
        mainMenuPanel.SetActive(false);
        tutorialPanel.SetActive(false);
        creditsPanel.SetActive(true);
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Game exited!");
    }
}