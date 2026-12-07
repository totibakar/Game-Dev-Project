using UnityEngine;

public class FirstFloorTrigger : MonoBehaviour
{
    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        HandlePlayerContact(other.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        HandlePlayerContact(collision.gameObject);
    }

    private void HandlePlayerContact(GameObject hitObject)
    {
        if (triggered) return;

        if (hitObject.CompareTag("Player") || hitObject.GetComponentInParent<FPS_Move>() != null)
        {
            triggered = true;
            if (SchoolDoorManager.instance != null)
            {
                SchoolDoorManager.instance.NotifyPlayerSteppedOnFirstFloor();
            }
        }
    }
}
