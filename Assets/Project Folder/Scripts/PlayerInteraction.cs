using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public float interactDistance = 3.5f;
    public LayerMask interactableLayer;

    [Header("UI Prompt")]
    [Tooltip("Optional UI object (e.g. 'Press E' text) shown when looking at a door.")]
    public GameObject interactPromptUI;

    private ProceduralDoor currentLookedAtDoor;

    void Update()
    {
        // Prevent interacting while dialog is open or on the exact frame it was closed with E
        if (DialogManager.instance != null &&
            (DialogManager.instance.IsDialogActive || Time.frameCount <= DialogManager.instance.LastClosedFrame))
        {
            return;
        }

        UpdateLookTarget();

        if (Input.GetKeyDown(KeyCode.E))
        {
            TryInteract();
        }
    }

    void UpdateLookTarget()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        // Include Default layer (layer 0) so ProceduralDoors on Default are still detected
        int mask = interactableLayer.value | 1;

        if (Physics.Raycast(ray, out hit, interactDistance, mask, QueryTriggerInteraction.Collide))
        {
            currentLookedAtDoor = hit.collider.GetComponentInParent<ProceduralDoor>();
        }
        else
        {
            currentLookedAtDoor = null;
        }

        if (interactPromptUI != null)
        {
            bool shouldShow = currentLookedAtDoor != null;
            if (interactPromptUI.activeSelf != shouldShow)
            {
                interactPromptUI.SetActive(shouldShow);
            }
        }
    }

    void TryInteract()
    {
        if (currentLookedAtDoor != null)
        {
            currentLookedAtDoor.Interact();
            return;
        }

        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactDistance, interactableLayer))
        {
            NoteItem note = hit.collider.GetComponent<NoteItem>();
            if (note != null)
            {
                note.CollectNote();
            }
        }
    }
}
