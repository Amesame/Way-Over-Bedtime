using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Binds the instanced artwork UI prefabs to the Night 1 flow.
/// Buttons are found by name under the Canvas, including inactive prefabs.
/// </summary>
public sealed class GameUiBinder : MonoBehaviour
{
    private GameObject pausePanel;
    private GameObject tutorialPanel;

    private void Start()
    {
        pausePanel = FindDeep("PausePanel");
        tutorialPanel = FindDeep("TutorialPanel");

        if (pausePanel != null) pausePanel.SetActive(false);
        if (tutorialPanel != null) tutorialPanel.SetActive(false);

        Bind("PauseHud", TogglePause);
        Bind("Resume", Resume);
        Bind("Retry", Retry);
        Bind("NightSelect", NightSelect);
        Bind("Continue", CloseTutorial);
        Bind("PrimaryAction", PrimaryResult);
        Bind("SecondaryAction", SecondaryResult);
    }

    private void Bind(string buttonName, UnityEngine.Events.UnityAction action)
    {
        foreach (Button button in GetComponentsInChildren<Button>(true))
        {
            if (button.name == buttonName)
            {
                button.onClick.AddListener(action);
            }
        }
    }

    private GameObject FindDeep(string name)
    {
        foreach (Transform child in GetComponentsInChildren<Transform>(true))
        {
            if (child.name == name)
            {
                return child.gameObject;
            }
        }

        return null;
    }

    public void TogglePause()
    {
        if (pausePanel == null) pausePanel = FindDeep("PausePanel");
        bool show = pausePanel != null && !pausePanel.activeSelf;
        if (show)
        {
            ShowPause();
        }
        else
        {
            Resume();
        }
    }

    public bool IsPauseVisible => pausePanel != null && pausePanel.activeSelf;

    public void ShowPause()
    {
        if (pausePanel == null) pausePanel = FindDeep("PausePanel");
        if (pausePanel != null) pausePanel.SetActive(true);
        NightController.Instance?.SetPaused(true);
    }

    public void Resume()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        NightController.Instance?.SetPaused(false);
    }

    public void CloseTutorial()
    {
        if (tutorialPanel != null) tutorialPanel.SetActive(false);
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameScene");
    }

    public void NightSelect()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("TitleScene");
    }

    public void PrimaryResult()
    {
        Retry();
    }

    public void SecondaryResult()
    {
        NightSelect();
    }
}
