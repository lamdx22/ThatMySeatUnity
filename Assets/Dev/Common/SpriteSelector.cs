using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SpriteSelector", menuName = "ScriptObject/SpriteSelector", order = 3)]
public class SpriteSelector : ScriptableObject
{
    [SerializeField] private List<Sprite> sprites;
    public List<Sprite> Sprites => sprites;

    public Sprite GetPrefabByName(string codeName)
    {
        Sprite p = sprites.Find(x => x.name == codeName);
        return p;
    }
}
