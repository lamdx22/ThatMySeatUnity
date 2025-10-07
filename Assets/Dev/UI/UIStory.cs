using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIStory : MonoBehaviour
{
    [SerializeField] private List<TextMeshProUGUI> storyNameTxt;
    [SerializeField] private TextMeshProUGUI levelUnlockTxt;
    [SerializeField] private GameObject comingSoonGroup;
    [SerializeField] private GameObject lockGroup;
    [SerializeField] private GameObject availableGroup;
    [SerializeField] private GameObject completeGroup;
    [SerializeField] private GameObject newTag;
    [SerializeField] private Slider progress;
    [SerializeField] private TextMeshProUGUI progressValue;
    [SerializeField] private GameObject unlockByGoldGroup;
    [SerializeField] private List<Image> artwork;
}
