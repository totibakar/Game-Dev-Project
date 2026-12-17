using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class SchoolDoorManager : MonoBehaviour
{
    public static SchoolDoorManager instance;

    [Header("Level Transition Objects")]
    public GameObject level1Exterior;
    public GameObject level2Interior;
    public MonoBehaviour herobrineStalker;
    [Tooltip("If true, disables herobrineStalker upon entering the school. Leave false to keep stalker active inside.")]
    public bool disableStalkerOnEnter = false;

    [Header("First Floor Entry Settings")]
    [Tooltip("Delay in seconds after stepping onto First Floor before Enter Door slams shut.")]
    public float doorSlamDelay = 2.0f;

    [Header("Exit Door Settings")]
    [Tooltip("If true, Exit Door stays locked from the inside until the final interior note is collected.")]
    public bool requireFinalNoteForExit = false;
    public bool finalNoteCollected = false;

    [Header("Events")]
    public UnityEvent OnEnterSchool;

    public bool HasEnteredSchool { get; private set; } = false;

    private ProceduralDoor enterDoor;
    private ProceduralDoor exitDoor;
    private bool entrySequenceStarted = false;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    public void RegisterDoor(ProceduralDoor door)
    {
        if (door.ResolvedDoorType == ProceduralDoor.DoorType.EnterDoor)
        {
            enterDoor = door;
        }
        else if (door.ResolvedDoorType == ProceduralDoor.DoorType.ExitDoor)
        {
            exitDoor = door;
        }
    }

    public void NotifyPlayerSteppedOnFirstFloor()
    {
        if (entrySequenceStarted || HasEnteredSchool) return;

        entrySequenceStarted = true;
        StartCoroutine(EnterSchoolSequence());
    }

    private IEnumerator EnterSchoolSequence()
    {
        yield return new WaitForSeconds(doorSlamDelay);

        if (enterDoor != null)
        {
            enterDoor.SlamShutAndLock();
        }

        HasEnteredSchool = true;

        if (disableStalkerOnEnter && herobrineStalker != null)
        {
            herobrineStalker.enabled = false;
        }

        if (level1Exterior != null)
        {
            level1Exterior.SetActive(false);
        }

        if (level2Interior != null)
        {
            level2Interior.SetActive(true);
        }

        OnEnterSchool?.Invoke();
    }

    public bool CanOpenExitDoor(out string lockedReason)
    {
        if (!HasEnteredSchool)
        {
            lockedReason = exitDoor != null ? exitDoor.exitDoorOutsideLockedMessage : "It's locked.";
            return false;
        }

        if (requireFinalNoteForExit && !finalNoteCollected)
        {
            lockedReason = exitDoor != null ? exitDoor.exitDoorFinalNoteLockedMessage : "It's still locked. I need to find the final note inside first.";
            return false;
        }

        lockedReason = string.Empty;
        return true;
    }

    public void MarkFinalNoteCollected()
    {
        finalNoteCollected = true;
    }
}
