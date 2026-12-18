using UnityEngine;

public class NoteGlow : MonoBehaviour
{
    [Header("Glow Settings")]
    public float highlightDistance = 15f; // Distance at which the note glows (10-20 meters)
    private Transform playerCamera;

    [Header("Visual References")]
    public Light noteGlowLight; // Drag your child point light here

    private NoteItem noteItem;
    private bool isDisabled = false;

    void Awake()
    {
        noteItem = GetComponent<NoteItem>();
        if (noteItem == null) noteItem = GetComponentInParent<NoteItem>();
    }

    void Start()
    {
        if (Camera.main != null)
        {
            playerCamera = Camera.main.transform;
        }

        if (noteGlowLight != null)
        {
            noteGlowLight.enabled = false; // Start with the glow turned off
        }
    }

    void Update()
    {
        if (isDisabled || (noteItem != null && noteItem.HasBeenRead))
        {
            TurnOffGlow();
            enabled = false;
            return;
        }

        if (playerCamera == null) return;

        // Check distance to player
        float distanceToPlayer = Vector3.Distance(transform.position, playerCamera.position);

        if (noteGlowLight != null)
        {
            noteGlowLight.enabled = distanceToPlayer <= highlightDistance;
        }
    }

    public void DisableGlow()
    {
        isDisabled = true;
        TurnOffGlow();
        enabled = false;
    }

    private void TurnOffGlow()
    {
        if (noteGlowLight == null) return;

        noteGlowLight.enabled = false;

        Behaviour halo = noteGlowLight.GetComponent("Halo") as Behaviour;
        if (halo != null) halo.enabled = false;

        // Also deactivate a separate child light GameObject (kills emissive orb/flare on it too)
        if (noteGlowLight.gameObject != gameObject &&
            noteGlowLight.GetComponent<NoteItem>() == null &&
            (noteItem == null || noteGlowLight.gameObject != noteItem.gameObject))
        {
            noteGlowLight.gameObject.SetActive(false);
        }
    }
}