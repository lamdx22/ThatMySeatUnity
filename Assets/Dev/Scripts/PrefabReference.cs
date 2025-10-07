using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrefabReference : MonoBehaviour
{
    public static PrefabReference Instance;
    public List<GameObject> Prefabs;
    private void Awake()
    {
        Instance = this;
    }
    public static GameObject GetPrefabs(string codeName)
    {
        return Instance.Prefabs.Find(a => a.name.Equals(codeName));
    }
}
