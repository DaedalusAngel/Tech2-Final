// Put this file in Assets/Editor/
using UnityEditor;
using UnityEngine;

public static class RebuildMeshColliders
{
    [MenuItem("Tools/Colliders/Rebuild Mesh Colliders (selected objects)")]
    static void Run()
    {
        if (Selection.gameObjects.Length == 0)
        {
            Debug.LogError("Select the Gate object in the Hierarchy first.");
            return;
        }

        int added = 0, fixedCount = 0, removed = 0;

        foreach (GameObject root in Selection.gameObjects)
        {
            // 1. Every object that has a visible mesh gets a collider using that same mesh
            foreach (MeshFilter mf in root.GetComponentsInChildren<MeshFilter>(true))
            {
                if (mf.sharedMesh == null) continue;

                MeshCollider mc = mf.GetComponent<MeshCollider>();
                if (mc == null)
                {
                    mc = Undo.AddComponent<MeshCollider>(mf.gameObject);
                    added++;
                }
                else
                {
                    Undo.RecordObject(mc, "Fix Mesh Collider");
                    fixedCount++;
                }

                mc.sharedMesh = mf.sharedMesh;
                mc.convex = false;
                mc.isTrigger = false;
                mc.enabled = true;
            }

            // 2. Remove colliders that have no visible mesh on the same object
            //    (empty parents, leftover ConvexHulls colliders, etc.)
            foreach (MeshCollider mc in root.GetComponentsInChildren<MeshCollider>(true))
            {
                MeshFilter mf = mc.GetComponent<MeshFilter>();
                if (mf == null || mf.sharedMesh == null)
                {
                    Undo.DestroyObjectImmediate(mc);
                    removed++;
                }
            }
        }

        Debug.Log($"Done. Added {added}, fixed {fixedCount}, removed {removed} Mesh Collider(s).");
    }
}
