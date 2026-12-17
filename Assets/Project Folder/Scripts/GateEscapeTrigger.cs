using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Attach to a BoxCollider (isTrigger = true) at the exit gate in Level 2.
/// Completes the level and loads the thankyou scene only when the escape objective is active.
/// </summary>
[RequireComponent(typeof(Collider))]
public class GateEscapeTrigger : MonoBehaviour
{
    [Header("Scene Transition")]
    [Tooltip("Exact name of the Thank You scene in Build Settings.")]
    public string thankYouSceneName = "thankyou";

    [Header("Early Trigger Reminder")]
    [Tooltip("Optional message shown if the player reaches the gate before collecting all interior notes.")]
    [TextArea(2, 3)]
    public string earlyTriggerMessage = "I can't leave yet! I still need to find all the notes inside the school. (Press E)";
    public float reminderCooldown = 5f;

    private bool hasEscaped = false;
    private float lastReminderTime = -999f;

    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasEscaped) return;
        if (!IsPlayer(other.gameObject)) return;

        bool canEscape = NoteManager.instance != null && NoteManager.instance.IsEscapeObjectiveActive;
        if (!canEscape)
        {
            Debug.Log("[GateEscapeTrigger] Escape objective is not active yet.");

            if (!string.IsNullOrEmpty(earlyTriggerMessage) && Time.time - lastReminderTime >= reminderCooldown)
            {
                lastReminderTime = Time.time;
                if (DialogManager.instance != null)
                {
                    DialogManager.instance.ShowDialog(earlyTriggerMessage);
                }
            }
            return;
        }

        hasEscaped = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(thankYouSceneName);
    }

    private bool IsPlayer(GameObject hitObject)
    {
        return hitObject.CompareTag("Player") || hitObject.GetComponentInParent<FPS_Move>() != null;
    }
}
