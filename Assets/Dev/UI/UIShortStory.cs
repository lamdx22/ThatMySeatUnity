using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class UIShortStory : MonoBehaviour
{
    [SerializeField] private List<TextMeshProUGUI> indexTxt;
    [SerializeField] private TextMeshProUGUI nameTxt;
    [SerializeField] private TextMeshProUGUI levelRequireTxt;
    [SerializeField] private GameObject lockGroup;
    [SerializeField] private GameObject levelRequireGroup;
    [SerializeField] private GameObject playGroup;
    [SerializeField] private GameObject completeGroup;
    public string CodeName;
    public int Index;
    public void SetData(int index, string shortName, int status)
    {
        this.Index = index;
        this.CodeName = shortName;
        nameTxt.text = Localization.Get(shortName);
        for (int i = 0; i < indexTxt.Count; i++)
        {
            indexTxt[i].text = $"{index}";
        }
        lockGroup.SetActive(status == -1);
        levelRequireGroup.SetActive(status == 0);
        playGroup.SetActive(status == 1);
        completeGroup.SetActive(status == 2);
        levelRequireTxt.text = string.Format(Localization.Get($"LockShortStory"), index - 1);
    }
    [UIDelegate]
    public void OnLoadLevel()
    {
    }
}
