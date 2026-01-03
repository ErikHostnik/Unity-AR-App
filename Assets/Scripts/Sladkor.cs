using UnityEngine;
using System.Collections.Generic;

public class Sladkor : ARInteractableObject
{
    private List<GameObject> sugarCubes = new List<GameObject>();

    private void Awake()
    {
        sugarCubes.Clear();

        foreach (Transform child in transform)
        {
            if (child.CompareTag("SugarCube"))
            {
                sugarCubes.Add(child.gameObject);
            }
        }

        if (sugarCubes.Count == 0)
        {
            Debug.LogWarning("[Sladkor] No sugar cubes found! Did you set the SugarCube tag?");
        }
    }

    public bool HasSugar()
    {
        return sugarCubes.Count > 0;
    }

    public void RemoveOneSugarCube()
    {
        if (sugarCubes.Count == 0)
            return;

        GameObject cube = sugarCubes[0];
        sugarCubes.RemoveAt(0);

        if (cube != null)
        {
            Destroy(cube);
        }
    }
}
