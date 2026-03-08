using UnityEngine;
using System.Collections.Generic;

public class CombineWalls : MonoBehaviour
{
    void Start()
    {
        MeshFilter[] filters = GetComponentsInChildren<MeshFilter>();

        List<CombineInstance> combines = new List<CombineInstance>();

        foreach (MeshFilter mf in filters)
        {
            if (mf.transform == transform) continue;

            CombineInstance ci = new CombineInstance();
            ci.mesh = mf.sharedMesh;
            ci.transform = mf.transform.localToWorldMatrix;

            combines.Add(ci);
            mf.gameObject.SetActive(false);
        }

        MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
        MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();

        Mesh combinedMesh = new Mesh();
        combinedMesh.CombineMeshes(combines.ToArray());

        meshFilter.mesh = combinedMesh;
    }
}