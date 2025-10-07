using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreasureItem : MonoBehaviour
{
    [SerializeField] private GameObject nonTreasure;
    [SerializeField] private TMPro.TMP_Text levelName;

    public RectTransform avaContainer;

    public void SetInfo(int index)
    {
        var maxLevel = ConfigManager.OtherConfig.TreasureLevel;
        levelName.text = string.Format(Localization.Get("Level"), index);
        nonTreasure.SetActive(index != maxLevel);

    }


}
