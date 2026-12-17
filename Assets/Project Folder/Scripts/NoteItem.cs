using UnityEngine;

public class NoteItem : MonoBehaviour
{
    [Header("Note Settings")]
    public string noteID; // Optional identifier if you want specific notes to trigger specific events

    [TextArea(3, 8)]
    public string noteContent = "A faded note...";

    private bool hasBeenRead = false;
    public bool HasBeenRead => hasBeenRead;

    public void ReadNote()
    {
        bool isFirstRead = !hasBeenRead;
        if (isFirstRead)
        {
            hasBeenRead = true;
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
            });
        }
        else if (isFirstRead && NoteManager.instance != null)
        {
            NoteManager.instance.OnNoteCollected();
        }
    }

    // Kept for backward compatibility with PlayerInteraction
    public void CollectNote()
    {
        ReadNote();
    }
}