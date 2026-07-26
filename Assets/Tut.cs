using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class TutorialManagers : MonoBehaviour
{
    [Header("Tutorial Panels")]
    public List<GameObject> panels; // All tutorial panels in order

    private int currentIndex = 0;

    void Start()
    {
        if (panels == null || panels.Count == 0)
        {
            Debug.LogWarning("TutorialManager: No panels assigned.");
            return;
        }

        // Hide all panels first
        foreach (var panel in panels)
            panel.SetActive(false);

        // Show the first panel
        panels[currentIndex].SetActive(true);

        // Automatically find Next buttons in all panels
        foreach (var panel in panels)
        {
            Button nextButton = panel.GetComponentInChildren<Button>(true); // true = search inactive
            if (nextButton != null)
                nextButton.onClick.AddListener(NextPanel);
        }
    }

    void NextPanel()
    {
        // Hide current panel
        panels[currentIndex].SetActive(false);

        currentIndex++;

        // If there’s another panel, show it
        if (currentIndex < panels.Count)
        {
            panels[currentIndex].SetActive(true);
        }
        else
        {
            Debug.Log("Tutorial finished — all panels hidden.");
        }
    }
}
