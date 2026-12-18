using UnityEngine;

public class NoteItem : MonoBehaviour
{
    [Header("Note Settings")]
    public string noteID; // Optional identifier if you want specific notes to trigger specific events

    [TextArea(3, 8)]
    public string noteContent = "A faded note...";

    [Header("Disable After Interaction")]
    [Tooltip("Disables the note GameObject after the player interacts with it.")]
    public bool disableNoteOnInteract = true;

    [Tooltip("If true, hides the note immediately on interact. If false, hides it after closing the dialog.")]
    public bool hideImmediately = true;

    public NoteGlow noteGlow;       // Optional: auto-found on this object, children, or parent
    public GameObject objectToHide; // Optional: leave empty to hide this GameObject

    private bool hasBeenRead = false;
    public bool HasBeenRead => hasBeenRead;

    void Awake()
    {
        if (noteGlow == null)
        {
            noteGlow = GetComponent<NoteGlow>();
            if (noteGlow == null) noteGlow = GetComponentInChildren<NoteGlow>(true);
            if (noteGlow == null) noteGlow = GetComponentInParent<NoteGlow>();
        }
    }

    public void ReadNote()
    {
        bool isFirstRead = !hasBeenRead;
        if (isFirstRead)
        {
            hasBeenRead = true;
        }

        // Turn off glow immediately on interaction
        if (noteGlow != null)
        {
            noteGlow.DisableGlow();
        }

        // Disable the note right away (DialogManager still receives noteContent and fires the close callback)
        if (disableNoteOnInteract && hideImmediately)
        {
            DisableNote();
        }

        if (DialogManager.instance != null)
        {
            // Increment NoteManager after closing so any completion dialog doesn't overwrite this note's text
            DialogManager.instance.ShowDialog(noteContent, () =>
            {
                if (isFirstRead && NoteManager.instance != null)
                {
                    NoteManager.instance.OnNoteCollected();
                }

                if (disableNoteOnInteract && !hideImmediately)
                {
                    DisableNote();
                }
            });
        }
        else
        {
            if (isFirstRead && NoteManager.instance != null)
            {
                NoteManager.instance.OnNoteCollected();
            }

            if (disableNoteOnInteract && !hideImmediately)
            {
                DisableNote();
            }
        }
    }

    private void DisableNote()
    {
        if (noteGlow != null)
        {
            noteGlow.DisableGlow();
        }

        GameObject target = objectToHide != null ? objectToHide : gameObject;
        target.SetActive(false);
    }

    // Kept for backward compatibility with PlayerInteraction
    public void CollectNote()
    {
        ReadNote();
    }
}