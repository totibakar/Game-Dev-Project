using UnityEngine;
using TMPro;

public class NoteManager : MonoBehaviour
{
    public static NoteManager instance;

    [Header("UI & Progress")]
    public TextMeshProUGUI noteCounterText;
    public int notesCollected = 0;
    public int totalNotesNeeded = 4;

    [Header("Objective UI")]
    public TextMeshProUGUI objectiveText; // Drag your ObjectiveText component here
    public string initialObjectiveText = "Find and read the scattered notes";
    public string completedObjectiveText = "Enter the School Building NOW!";

    [Header("Dialog Messages")]
    [TextArea(2, 4)]
    public string introDialogMessage = "I wonder what secrets I could discover in a place like this. I heard that there are missing notes that tells us stories of this place scattered around the grounds! (Press E)";
    [TextArea(2, 4)]
    public string completedDialogMessage = "I think that's all the notes there are here. Maybe I can find some more inside the school building. There's only one way to find out! (Press E)";

    public bool IsEscapeObjectiveActive { get; private set; } = false;
    private bool enableEscapeOnComplete = false;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateUI();

        Invoke("TriggerIntroDialog", 0.1f);
    }

    void TriggerIntroDialog()
    {
        if (DialogManager.instance != null && !string.IsNullOrEmpty(introDialogMessage))
        {
            DialogManager.instance.ShowDialog(introDialogMessage);
        }
    }

    /// <summary>
    /// Resets note progress for a new gameplay phase (e.g. entering the school interior).
    /// </summary>
    public void StartNewPhase(
        int newTotalNotesNeeded,
        string newActiveObjective,
        string newCompletedObjective,
        string entryDialog = "",
        string newCompletedDialog = "",
        bool enablesEscapeOnComplete = true)
    {
        notesCollected = 0;
        totalNotesNeeded = Mathf.Max(1, newTotalNotesNeeded);
        initialObjectiveText = newActiveObjective;
        completedObjectiveText = newCompletedObjective;
        completedDialogMessage = newCompletedDialog;
        enableEscapeOnComplete = enablesEscapeOnComplete;
        IsEscapeObjectiveActive = false;

        UpdateUI();

        if (DialogManager.instance != null && !string.IsNullOrEmpty(entryDialog))
        {
            DialogManager.instance.ShowDialog(entryDialog);
        }
    }

    public void OnNoteCollected()
    {
        notesCollected++;
        UpdateUI();

        if (notesCollected >= totalNotesNeeded)
        {
            Debug.Log("All notes collected for current phase!");

            bool inSchoolInterior = SchoolDoorManager.instance != null && SchoolDoorManager.instance.HasEnteredSchool;
            if (enableEscapeOnComplete || inSchoolInterior)
            {
                IsEscapeObjectiveActive = true;
                if (SchoolDoorManager.instance != null)
                {
                    SchoolDoorManager.instance.MarkFinalNoteCollected();
                }
            }

            // --- POST-COLLECTION DIALOG TRIGGER ---
            if (DialogManager.instance != null && !string.IsNullOrEmpty(completedDialogMessage))
            {
                DialogManager.instance.ShowDialog(completedDialogMessage);
            }
        }
    }

    void UpdateUI()
    {
        if (noteCounterText != null)
        {
            noteCounterText.text = $"\nNotes Read: {notesCollected}/{totalNotesNeeded}";
        }

        // Update objective description when all notes are gathered
        if (objectiveText != null)
        {
            if (notesCollected >= totalNotesNeeded)
            {
                objectiveText.text = completedObjectiveText;
            }
            else
            {
                objectiveText.text = initialObjectiveText;
            }
        }
    }

    // ADD THIS METHOD SO THE DOOR TRIGGER CAN CHECK PROGRESS
    public bool AreAllNotesCollected()
    {
        return notesCollected >= totalNotesNeeded;
    }
}