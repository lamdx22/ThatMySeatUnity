using Hiker.GUI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIFeatureButton : MonoBehaviour
{
    public FeatureType FeatureType;
    [SerializeField] private GameObject unlockGroup;
    [SerializeField] private GameObject lockGroup;
    [SerializeField] private TextMeshProUGUI levelRequireLb;
    [SerializeField] private Button button;
    private int levelRequire;
    public void CheckUnlock()
    {
        levelRequire = ConfigManager.OtherConfig.FeatureLevelRequires[FeatureType.ToString()];
        int levelPlaying = GameClient.Instance.UInfo.Progress.CurLevel + 1;
        if (levelRequireLb)
        {
            this.levelRequireLb.text = string.Format(Localization.Get("FunctionLevelRequiredLb"), levelRequire);
        }
        if (button)
            button.interactable = levelPlaying >= levelRequire;
        if (unlockGroup != null)
        {
            this.unlockGroup.SetActive(levelPlaying >= levelRequire);
        }
        if (lockGroup != null)
        {
            this.lockGroup.SetActive(levelPlaying < levelRequire);
        }
    }
    [UIDelegate]
    public void OnLockClick()
    {
        PopupMessage.Create(MessagePopupType.TEXT, string.Format(Localization.Get("UnlockMessage"),this.levelRequire));
    }
}
