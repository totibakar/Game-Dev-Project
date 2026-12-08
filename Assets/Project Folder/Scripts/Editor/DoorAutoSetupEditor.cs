using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class DoorAutoSetupEditor
{
    private const string OpenDoorClipPath = "Assets/Project Folder/Audio/Interior Audio/OpenDoor.mp3";
    private const string CloseDoorClipPath = "Assets/Project Folder/Audio/Interior Audio/CloseDoor.mp3";
    private const string TriggerChildName = "DoorInteractTrigger";
    private const float DoubleDoorPairDistance = 2.5f;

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
        List<ProceduralDoor> configuredDoors = new List<ProceduralDoor>();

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

            Undo.RecordObject(door, "Configure School Door");
            if (openClip != null) door.doorOpenClip = openClip;
            if (closeClip != null) door.doorCloseClip = closeClip;

            if (IsRightNamedDoor(objName))
            {
                door.hingeSide = ProceduralDoor.HingeSide.Right;
            }
            else
            {
                door.hingeSide = ProceduralDoor.HingeSide.Left;
            }

            EnsureInteractionTrigger(go);

            EditorUtility.SetDirty(door);
            EditorUtility.SetDirty(go);
            configuredDoors.Add(door);
        }

        AssignDoubleDoorHingeSides(configuredDoors);

        if (configuredDoors.Count > 0)
        {
            EditorSceneManager.MarkAllScenesDirty();
        }

        Debug.Log($"[DoorAutoSetup] Configured {configuredDoors.Count} door(s) in the scene.");
    }

    private static bool IsRightNamedDoor(string name)
    {
        return name.Contains("Right") || name.EndsWith("_R") || name.EndsWith("2");
    }

    private static void AssignDoubleDoorHingeSides(List<ProceduralDoor> doors)
    {
        HashSet<ProceduralDoor> paired = new HashSet<ProceduralDoor>();

        for (int i = 0; i < doors.Count; i++)
        {
            ProceduralDoor a = doors[i];
            if (paired.Contains(a)) continue;

            for (int j = i + 1; j < doors.Count; j++)
            {
                ProceduralDoor b = doors[j];
                if (paired.Contains(b)) continue;

                float dist = Vector3.Distance(a.transform.position, b.transform.position);
                if (dist > DoubleDoorPairDistance) continue;

                // Check if they face roughly the same direction
                if (Vector3.Dot(a.transform.forward, b.transform.forward) < 0.7f) continue;

                paired.Add(a);
                paired.Add(b);

                // Respect explicit Right naming if present
                if (IsRightNamedDoor(b.gameObject.name) && !IsRightNamedDoor(a.gameObject.name))
                {
                    a.hingeSide = ProceduralDoor.HingeSide.Left;
                    b.hingeSide = ProceduralDoor.HingeSide.Right;
                }
                else if (IsRightNamedDoor(a.gameObject.name) && !IsRightNamedDoor(b.gameObject.name))
                {
                    a.hingeSide = ProceduralDoor.HingeSide.Right;
                    b.hingeSide = ProceduralDoor.HingeSide.Left;
                }
                else
                {
                    // Otherwise assign based on relative position along the door's horizontal axis
                    Vector3 delta = b.transform.position - a.transform.position;
                    bool bIsGreater = Mathf.Abs(delta.x) >= Mathf.Abs(delta.z) ? delta.x > 0f : delta.z > 0f;
                    a.hingeSide = bIsGreater ? ProceduralDoor.HingeSide.Left : ProceduralDoor.HingeSide.Right;
                    b.hingeSide = bIsGreater ? ProceduralDoor.HingeSide.Right : ProceduralDoor.HingeSide.Left;
                }

                EditorUtility.SetDirty(a);
                EditorUtility.SetDirty(b);
                break;
            }
        }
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
