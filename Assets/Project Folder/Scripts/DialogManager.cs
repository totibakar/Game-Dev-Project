using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class DialogManager : MonoBehaviour
{
    public static DialogManager instance;

    [Header("UI References")]
    public GameObject dialogPanel;
    public Image dimmedBackground; // Optional full-screen semi-transparent black Image
    public TextMeshProUGUI dialogText;

    [Header("Player Control Reference")]
    public MonoBehaviour playerMovement; // Drag your player movement script here

    private bool isDialogActive = false;
    private int openedFrame = -1;
    public bool IsDialogActive => isDialogActive;
    public int LastClosedFrame { get; private set; } = -1;
    private System.Action onDialogClosedCallback;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Update()
    {
        // Ignore the frame the dialog was opened so pressing E to read a note doesn't immediately close it
        if (isDialogActive && Time.frameCount > openedFrame && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space)))
        {
            CloseDialog();
        }
    }

    public void ShowDialog(string message, System.Action onClosed = null)
    {
        if (dimmedBackground != null) dimmedBackground.gameObject.SetActive(true);
        if (dialogPanel != null) dialogPanel.SetActive(true);
        if (dialogText != null) dialogText.text = message;

        isDialogActive = true;
        openedFrame = Time.frameCount;
        onDialogClosedCallback = onClosed;

        // Freeze player movement & mouse look while reading
        if (playerMovement != null) playerMovement.enabled = false;

        // Unlock cursor so they can see/click if needed
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void CloseDialog()
    {
        if (dimmedBackground != null) dimmedBackground.gameObject.SetActive(false);
        if (dialogPanel != null) dialogPanel.SetActive(false);
        isDialogActive = false;
        LastClosedFrame = Time.frameCount;

        Time.timeScale = 1f;

        // Restore player movement
        if (playerMovement != null) playerMovement.enabled = true;

        // Re-lock cursor for gameplay
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Run any follow-up event (like unlocking doors or starting timers)
        onDialogClosedCallback?.Invoke();
        onDialogClosedCallback = null;
    }
}