using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class DoorAutoSetupEditor
{
    private const string OpenDoorClipPath = "Assets/Project Folder/Audio/Interior Audio/OpenDoor.mp3";
    private const string CloseDoorClipPath = "Assets/Project Folder/Audio/Interior Audio/CloseDoor.mp3";
    private const string TriggerChildName = "DoorInteractTrigger";

    [MenuItem("Tools/Setup School Doors")]
    public static void SetupSchoolDoors()
    {
        AudioClip openClip = AssetDatabase.LoadAssetAtPath<AudioClip>(OpenDoorClipPath);
        AudioClip closeClip = AssetDatabase.LoadAssetAtPath<AudioClip>(CloseDoorClipPath);

        if (openClip == null)
        {
            Debug.LogWarning($"[DoorAutoSetup] Could not find OpenDoor.mp3 at '{OpenDoorClipPath}'.");
        }
        if (closeClip == null)
        {
            Debug.LogWarning($"[DoorAutoSetup] Could not find CloseDoor.mp3 at '{CloseDoorClipPath}'.");
        }

        GameObject[] allObjects = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        int configuredCount = 0;

        foreach (GameObject go in allObjects)
        {
            if (!go.scene.IsValid()) continue;

            string objName = go.name.Trim();
            if (objName == TriggerChildName) continue;

            bool isTargetDoor = objName == "Enter Door"
                || objName == "Exit Door"
                || objName == "Locked Door"
                || objName.Contains("Door");

            if (!isTargetDoor) continue;

            // Skip parent container folders that don't have a Renderer/MeshFilter
            if (go.GetComponent<Renderer>() == null && go.GetComponent<MeshFilter>() == null)
            {
                continue;
            }

            if (go.GetComponent<Collider>() == null)
            {
                Undo.AddComponent<BoxCollider>(go);
            }

            ProceduralDoor door = go.GetComponent<ProceduralDoor>();
            if (door == null)
            {
                door = Undo.AddComponent<ProceduralDoor>(go);
            }

            Undo.RecordObject(door, "Assign Door Audio Clips");
            if (openClip != null) door.doorOpenClip = openClip;
            if (closeClip != null) door.doorCloseClip = closeClip;

            EnsureInteractionTrigger(go);

            EditorUtility.SetDirty(door);
            EditorUtility.SetDirty(go);
            configuredCount++;
        }

        if (configuredCount > 0)
        {
            EditorSceneManager.MarkAllScenesDirty();
        }

        Debug.Log($"[DoorAutoSetup] Configured {configuredCount} door(s) in the scene.");
    }

    private static void EnsureInteractionTrigger(GameObject doorObj)
    {
        Transform existingTrigger = doorObj.transform.Find(TriggerChildName);
        GameObject triggerObj;

        if (existingTrigger == null)
        {
            triggerObj = new GameObject(TriggerChildName);
            Undo.RegisterCreatedObjectUndo(triggerObj, "Create Door Interact Trigger");
            triggerObj.transform.SetParent(doorObj.transform, false);
        }
        else
        {
            triggerObj = existingTrigger.gameObject;
        }

        triggerObj.layer = doorObj.layer;

        BoxCollider triggerCol = triggerObj.GetComponent<BoxCollider>();
        if (triggerCol == null)
        {
            triggerCol = Undo.AddComponent<BoxCollider>(triggerObj);
        }

        triggerCol.isTrigger = true;

        BoxCollider physicalCol = doorObj.GetComponent<BoxCollider>();
        if (physicalCol != null)
        {
            triggerCol.center = physicalCol.center;
            // Pad width/depth slightly so raycasts hit easily without blocking movement
            triggerCol.size = new Vector3(
                physicalCol.size.x * 1.25f + 0.3f,
                physicalCol.size.y * 1.05f,
                physicalCol.size.z * 1.25f + 0.8f
            );
        }
        else
        {
            triggerCol.size = new Vector3(1.5f, 2.2f, 1.5f);
        }

        EditorUtility.SetDirty(triggerCol);
    }
}
