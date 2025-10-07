using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UICharacterSlot : MonoBehaviour
{
    public UICharacter UICharacter;

    public void SetData(string name)
    {
        UICharacter.SetData(name);
    }
}
