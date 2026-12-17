using UnityEngine;

/// <summary>
/// Attach to a BoxCollider (isTrigger = true) inside the school entrance area in Level 2.
/// Resets the note counter for the school interior phase, updates objectives/dialog,
/// and notifies SchoolDoorManager to slam/lock the entrance door behind the player.
/// </summary>
[RequireComponent(typeof(Collider))]
public class SchoolInteriorEntryTrigger : MonoBehaviour
{
    [Header("Interior Phase Note Settings")]
    [Tooltip("Number of notes the player must collect inside the school.")]
    public int interiorNotesNeeded = 6;

    [Header("Objective Texts")]
    public string interiorObjectiveText = "Find the notes inside the school";
    public string escapeObjectiveText = "Escape back to the gate!";

    [Header("Optional Dialog Messages")]
    [TextArea(2, 4)]
    public string entryDialogMessage = "The door slammed shut... I need to find the remaining notes inside and get out of here! (Press E)";
    [TextArea(2, 4)]
    public string allInteriorNotesDialogMessage = "That's all of them! I need to escape back to the gate NOW! (Press E)";

    [Header("Trigger Settings")]
    [Tooltip("If true, this trigger only fires once.")]
    public bool triggerOnce = true;

    private bool hasTriggered = false;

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
        if (triggerOnce && hasTriggered) return;

        if (!IsPlayer(other.gameObject)) return;

        hasTriggered = true;

        // 1. Reset note counter & switch objective to the school interior phase
        if (NoteManager.instance != null)
        {
            NoteManager.instance.StartNewPhase(
                interiorNotesNeeded,
                interiorObjectiveText,
                escapeObjectiveText,
                entryDialogMessage,
                allInteriorNotesDialogMessage,
                enablesEscapeOnComplete: true
            );
        }
        else
        {
            Debug.LogWarning("[SchoolInteriorEntryTrigger] NoteManager.instance is null.");
        }

        // 2. Coordinate with SchoolDoorManager (slams Enter Door, toggles exterior/interior, handles stalker)
        if (SchoolDoorManager.instance != null)
        {
            SchoolDoorManager.instance.NotifyPlayerSteppedOnFirstFloor();
        }
        else
        {
            Debug.LogWarning("[SchoolInteriorEntryTrigger] SchoolDoorManager.instance is null.");
        }
    }

    /// <summary>
    /// Allows resetting this trigger if needed (e.g., for testing or checkpoint resets).
    /// </summary>
    public void ResetTrigger()
    {
        hasTriggered = false;
    }

    private bool IsPlayer(GameObject hitObject)
    {
        return hitObject.CompareTag("Player") || hitObject.GetComponentInParent<FPS_Move>() != null;
    }
}
