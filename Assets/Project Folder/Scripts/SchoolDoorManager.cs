using System.Collections;
using System.Collections.Generic;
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
    [Tooltip("Delay in seconds after stepping onto First Floor before Enter Doors slam shut.")]
    public float doorSlamDelay = 2.0f;

    [Header("Exit Door Settings")]
    [Tooltip("If true, Exit Door stays locked from the inside until the final interior note is collected.")]
    public bool requireFinalNoteForExit = false;
    public bool finalNoteCollected = false;

    [Header("Events")]
    public UnityEvent OnEnterSchool;

    public bool HasEnteredSchool { get; private set; } = false;

    private readonly List<ProceduralDoor> enterDoors = new List<ProceduralDoor>();
    private readonly List<ProceduralDoor> exitDoors = new List<ProceduralDoor>();
    private bool entrySequenceStarted = false;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    public void RegisterDoor(ProceduralDoor door)
    {
        if (door == null) return;

        if (door.ResolvedDoorType == ProceduralDoor.DoorType.EnterDoor)
        {
            if (!enterDoors.Contains(door))
            {
                enterDoors.Add(door);
            }
        }
        else if (door.ResolvedDoorType == ProceduralDoor.DoorType.ExitDoor)
        {
            if (!exitDoors.Contains(door))
            {
                exitDoors.Add(door);
            }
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
        if (doorSlamDelay > 0f)
        {
            yield return new WaitForSeconds(doorSlamDelay);
        }

        int slammedCount = 0;
        foreach (ProceduralDoor door in enterDoors)
        {
            if (door != null)
            {
                door.SlamShutAndLock();
                slammedCount++;
            }
        }

        if (slammedCount == 0)
        {
            Debug.LogWarning("[SchoolDoorManager] No EnterDoor registered — check that the entrance doors have ProceduralDoor set to EnterDoor.");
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
        ProceduralDoor firstExitDoor = GetFirstExitDoor();

        if (!HasEnteredSchool)
        {
            lockedReason = firstExitDoor != null ? firstExitDoor.exitDoorOutsideLockedMessage : "It's locked.";
            return false;
        }

        if (requireFinalNoteForExit && !finalNoteCollected)
        {
            lockedReason = firstExitDoor != null ? firstExitDoor.exitDoorFinalNoteLockedMessage : "It's still locked. I need to find the final note inside first.";
            return false;
        }

        lockedReason = string.Empty;
        return true;
    }

    private ProceduralDoor GetFirstExitDoor()
    {
        foreach (ProceduralDoor door in exitDoors)
        {
            if (door != null) return door;
        }
        return null;
    }

    public void MarkFinalNoteCollected()
    {
        finalNoteCollected = true;
    }
}