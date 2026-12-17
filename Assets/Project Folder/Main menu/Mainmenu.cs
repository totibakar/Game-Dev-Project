using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Mainmenu : MonoBehaviour
{
    // Add HoverEnlarger to every button in the scene automatically
    public bool enlargeAllButtons = true;

    void Start()
    {
        if (!enlargeAllButtons) return;

        foreach (Button b in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (b.GetComponent<HoverEnlarger>() == null)
                b.gameObject.AddComponent<HoverEnlarger>();
        }
    }

    // LoadScene
    public void NewGame()
    {
        ProgressBar.nextScene = "Level 1 - Intro (latest)";
        SceneManager.LoadScene("Loading_Screen");
    }
    public void OpenSettings()
    {
        SceneManager.LoadScene("SettingsPopUp");
    }

    public void OpenCredits()
    {
        SceneManager.LoadScene("CreditsPopUp");
    }

    public void ClosePopup()
    {
        SceneManager.LoadScene("Main Menu");
    }

    // Quit
    public void Quit()
    {
        Application.Quit();
        Debug.Log("Player has quit the game");
    }
}

// Enlarges a UI element slightly while the mouse is over it
public class HoverEnlarger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float sizeDifference = 1.05f;

    private Vector3 originalSize;
    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        originalSize = rectTransform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        rectTransform.localScale = originalSize * sizeDifference;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        rectTransform.localScale = originalSize;
    }

    private void OnDisable()
    {
        // avoid a stuck enlarged button if it is hidden while hovered
        if (rectTransform != null) rectTransform.localScale = originalSize;
    }
}