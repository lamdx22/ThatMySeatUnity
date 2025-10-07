using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[AddComponentMenu("UI/UI Selectable Sound")]
[RequireComponent(typeof(Selectable))]
public class UISelectableSound : MonoBehaviour, IPointerClickHandler
{
    public AudioClip sound;

    void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
    {
        if (sound != null && GameSoundManager.instance)
        {
            GameSoundManager.instance.PlaySound(sound);
        }
    }
}
