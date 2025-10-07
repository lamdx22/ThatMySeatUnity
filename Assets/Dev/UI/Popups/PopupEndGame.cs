using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class PopupEndGame : GamePopupBase
{
    private static PopupEndGame Instance;
    [SerializeField] private GameObject winGroup;
    [SerializeField] private GameObject loseGroup;
    [SerializeField] private AudioClip winSound;
    [SerializeField] private GameObject noGoldGroup;
    [SerializeField] private GameObject hasGoldGroup;
    [SerializeField] private TextMeshProUGUI rewardGoldClaim;
    [SerializeField] private TextMeshProUGUI rewardGoldClaimX3;
    [SerializeField] private ParticleSystem[] fireworkRibbons;
    private int goldReward;
    private int levelIndex;
    public static void Create(bool win)
    {
        if (Instance != null)
            return;
        Instance = GamePopupManager.Create<PopupEndGame>("PopupEndGame");
        Instance.SetData(win);
    }
    private void SetData(bool win)
    {
        int m = 0;
        goldReward = 0;
        if (win)
        {
            GameSoundManager.instance.PlaySound(winSound);
            InvokeRepeating("PlayFireworkRibbon", 0, 3);
        }
        noGoldGroup.SetActive(true);
        hasGoldGroup.SetActive(false);
        //GameClient.Instance.EndGame(win, GameManager.GameManagerInstance.GameMode);
        winGroup.SetActive(win);
        loseGroup.SetActive(!win);
    }
    [MethodString]
    private void PlayFireworkRibbon()
    {
        for (int i = 0; i < fireworkRibbons.Length; i++)
        {
            int j = i;
            Utils.DoAction(this, () =>
            {
                fireworkRibbons[j].Play();
            }, 0.2f + j * 0.2f);
        }
    }
    public override void OnClose()
    {
        base.OnClose();
        CancelInvoke("PlayFireworkRibbon");
        if (PopupTransition.Instance != null)
        {
            PopupTransition.Instance.OnClose();
        }
    }
}
