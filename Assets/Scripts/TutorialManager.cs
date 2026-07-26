using UnityEngine;
using UnityEngine.UI;
using System;

public class TutorialManager : MonoBehaviour
{
    [Header("Tutorial UI")]
    public GameObject firstPanel;
    public GameObject secondPanel;
    public Button nextButton;
    public Button startGameButton;

    // Event to notify that the game has started
    public static event Action OnGameStarted;

    void Start()
    {
        // Check if all references are properly assigned
        if (firstPanel == null || secondPanel == null || nextButton == null || startGameButton == null)
        {
            Debug.LogWarning("TutorialManager: Missing UI references.");
            return;
        }

        // Show the first panel only
        firstPanel.SetActive(true);
        secondPanel.SetActive(false);

        // Pause the game during the tutorial
        Time.timeScale = 0f;

        // Add button listeners
        nextButton.onClick.AddListener(ShowSecondPanel);
        startGameButton.onClick.AddListener(StartGame);
    }

    private void ShowSecondPanel()
    {
        // Hide the first panel, show the second
        firstPanel.SetActive(false);
        secondPanel.SetActive(true);

        // Hide the Next button since we’re at the final step
        nextButton.gameObject.SetActive(false);
    }

    private void StartGame()
    {
        Debug.Log("Tutorial complete — starting game.");

        // Hide the second panel
        secondPanel.SetActive(false);

        // Resume gameplay
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGame();
        }
        else
        {
            Debug.LogWarning("GameManager.Instance is NULL! Unpausing manually.");
            Time.timeScale = 1f; // Fallback: unpause if no GameManager
        }

        // Notify any listeners that the game has started
        OnGameStarted?.Invoke();
    }
}