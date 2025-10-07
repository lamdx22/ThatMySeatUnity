using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PrefabsSelector", menuName = "ScriptObject/PrefabsSelector", order = 2)]
public class PrefabSelector : ScriptableObject
{
    [SerializeField] private List<GameObject> prefabs;

    public T GetPrefabByName<T>(string codeName)
    {
        GameObject p = prefabs.Find(x => x.name == codeName);
        return p.GetComponent<T>();
    }
    public GameObject GetPrefabByName(string codeName)
    {
        GameObject p = prefabs.Find(x => x.name == codeName);
        return p;
    }
}
