using System.Collections;
using UnityEngine;

public class ProceduralDoor : MonoBehaviour
{
    public enum DoorType
    {
        AutoDetectByName,
        EnterDoor,
        ExitDoor,
        LockedDoor,
        ClassroomDoor
    }

    public enum HingeSide
    {
        Left,
        Right
    }

    [Header("Door Identity")]
    [Tooltip("Leave as AutoDetectByName to automatically match 'Enter Door', 'Exit Door', 'Locked Door', or any other name as ClassroomDoor.")]
    public DoorType doorType = DoorType.AutoDetectByName;

    [Header("Swing Animation")]
    public HingeSide hingeSide = HingeSide.Left;
    public float openAngle = 90f;
    public float openSpeed = 3f;
    public float slamSpeed = 10f;

    [Header("Audio Clips")]
    public AudioClip doorOpenClip;
    public AudioClip doorCloseClip;
    public AudioClip lockedRattleClip;

    [Header("Messages")]
    public string enterDoorLockedMessage = "The school doors are locked. I need to collect all the notes outside first. (Press E)";
    public string enterDoorPermanentlyLockedMessage = "It's slammed shut and won't budge. I'm trapped inside... (Press E)";
    public string lockedDoorMessage = "This door is locked. I need to find another door.";
    public string exitDoorOutsideLockedMessage = "This door is locked. I need to find another door.";
    public string exitDoorInsideLockedMessage = "The exit is locked. (Press E)";
    public string exitDoorFinalNoteLockedMessage = "It's still locked. I need to find the final note inside first. (Press E)";

    private AudioSource audioSource;
    private Vector3 hingePoint;
    private float currentAngle = 0f;
    private Coroutine swingCoroutine;

    private bool isOpen = false;
    private bool isPermanentlyLocked = false;

    public DoorType ResolvedDoorType { get; private set; }

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1f;
        }

        ResolveDoorType();
    }

    void Start()
    {
        ComputeHingePoint();

        if (SchoolDoorManager.instance != null)
        {
            SchoolDoorManager.instance.RegisterDoor(this);
        }
    }

    private void ComputeHingePoint()
    {
        Renderer rend = GetComponentInChildren<Renderer>();
        if (rend != null)
        {
            Bounds b = rend.bounds;
            bool useMax = hingeSide == HingeSide.Right;
            if (b.size.x >= b.size.z)
            {
                float x = useMax ? b.max.x : b.min.x;
                hingePoint = new Vector3(x, b.center.y, b.center.z);
            }
            else
            {
                float z = useMax ? b.max.z : b.min.z;
                hingePoint = new Vector3(b.center.x, b.center.y, z);
            }
        }
        else
        {
            hingePoint = transform.position;
        }
    }

    private void ResolveDoorType()
    {
        if (doorType != DoorType.AutoDetectByName)
        {
            ResolvedDoorType = doorType;
            return;
        }

        string objName = gameObject.name.Trim();
        if (objName == "Enter Door")
        {
            ResolvedDoorType = DoorType.EnterDoor;
        }
        else if (objName == "Exit Door")
        {
            ResolvedDoorType = DoorType.ExitDoor;
        }
        else if (objName == "Locked Door")
        {
            ResolvedDoorType = DoorType.LockedDoor;
        }
        else
        {
            ResolvedDoorType = DoorType.ClassroomDoor;
        }
    }

    public void Interact()
    {
        switch (ResolvedDoorType)
        {
            case DoorType.EnterDoor:
                HandleEnterDoor();
                break;

            case DoorType.LockedDoor:
                PlayClip(lockedRattleClip);
                ShowMessage(lockedDoorMessage);
                break;

            case DoorType.ExitDoor:
                HandleExitDoor();
                break;

            case DoorType.ClassroomDoor:
                ToggleDoor();
                break;
        }
    }

    private void HandleEnterDoor()
    {
        if (isPermanentlyLocked)
        {
            PlayClip(lockedRattleClip);
            ShowMessage(enterDoorPermanentlyLockedMessage);
            return;
        }

        bool allExteriorNotesCollected = NoteManager.instance != null && NoteManager.instance.AreAllNotesCollected();
        if (!allExteriorNotesCollected)
        {
            PlayClip(lockedRattleClip);
            ShowMessage(enterDoorLockedMessage);
            return;
        }

        if (!isOpen)
        {
            OpenDoor();
        }
    }

    private void HandleExitDoor()
    {
        bool hasEnteredSchool = SchoolDoorManager.instance != null && SchoolDoorManager.instance.HasEnteredSchool;

        // From the outside (before entering the school), behaves like Locked Door
        if (!hasEnteredSchool)
        {
            PlayClip(lockedRattleClip);
            ShowMessage(exitDoorOutsideLockedMessage);
            return;
        }

        // From the inside, check if unlocked
        if (SchoolDoorManager.instance != null && !SchoolDoorManager.instance.CanOpenExitDoor(out string reasonMessage))
        {
            PlayClip(lockedRattleClip);
            ShowMessage(string.IsNullOrEmpty(reasonMessage) ? exitDoorInsideLockedMessage : reasonMessage);
            return;
        }

        ToggleDoor();
    }

    public void ToggleDoor()
    {
        if (isOpen)
        {
            CloseDoor(openSpeed);
        }
        else
        {
            OpenDoor();
        }
    }

    public void OpenDoor()
    {
        if (Mathf.Abs(currentAngle) < 0.01f)
        {
            ComputeHingePoint();
        }
        isOpen = true;
        PlayClip(doorOpenClip);
        float targetAngle = hingeSide == HingeSide.Right ? -openAngle : openAngle;
        StartSwing(targetAngle, openSpeed);
    }

    public void CloseDoor(float speed)
    {
        isOpen = false;
        PlayClip(doorCloseClip);
        StartSwing(0f, speed);
    }

    public void SlamShutAndLock()
    {
        isPermanentlyLocked = true;
        CloseDoor(slamSpeed);
    }

    private void StartSwing(float targetAngle, float speed)
    {
        if (swingCoroutine != null)
        {
            StopCoroutine(swingCoroutine);
        }
        swingCoroutine = StartCoroutine(SwingRoutine(targetAngle, speed));
    }

    private IEnumerator SwingRoutine(float targetAngle, float speed)
    {
        while (Mathf.Abs(targetAngle - currentAngle) > 0.1f)
        {
            float nextAngle = Mathf.Lerp(currentAngle, targetAngle, Time.deltaTime * speed);
            float delta = nextAngle - currentAngle;
            transform.RotateAround(hingePoint, Vector3.up, delta);
            currentAngle = nextAngle;
            yield return null;
        }

        float finalDelta = targetAngle - currentAngle;
        if (Mathf.Abs(finalDelta) > 0.0001f)
        {
            transform.RotateAround(hingePoint, Vector3.up, finalDelta);
            currentAngle = targetAngle;
        }
        swingCoroutine = null;
    }

    private void PlayClip(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    private void ShowMessage(string message)
    {
        if (DialogManager.instance != null)
        {
            DialogManager.instance.ShowDialog(message);
        }
        else
        {
            Debug.Log(message);
        }
    }
}
