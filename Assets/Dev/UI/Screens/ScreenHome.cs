using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static GameManager;
using Hiker.GUI;
using System.Linq;
using UnityEngine.UI;
public class ScreenHome : ScreenBase
{
    [SerializeField] private List<TextMeshProUGUI> progress;
    [SerializeField] private TextMeshProUGUI levelModeTxt;
    [SerializeField] private GameObject comingSoon;
    [SerializeField] private GameObject progressGroup;
    [SerializeField] private Image playBtn;
    [SerializeField] private Sprite[] playSprites;
    [SerializeField] private GameObject[] chairs;
    [SerializeField] private TextMeshProUGUI[] levelCurs;
    [SerializeField] private UIGadgetSideAnimate gadgetLeft;
    [SerializeField] private UIGadgetSideAnimate gadgetRight;
    private UIFeatureButton[] allFeatures;
    private bool getData = false;
    private bool getAllFeatures = false;
    private void Start()
    {
        GameTimer.OnStart();
    }
    public override void OnActive()
    {
        base.OnActive();
        if (!getData)
        {
            getData = true;
            //GameClient.Init();
        }
        Init();
        CheckAllFeatures();
        CheckShowPopupCanClaim();
        GameSoundManager.instance.StartMainMusic();
        gadgetLeft.Play();
        gadgetRight.Play();
    }
    private void Init()
    {
        for (int i = 0; i < levelCurs.Length; i++)
        {
            levelCurs[i].text = $"{GameClient.Instance.UInfo.Progress.CurLevel + 1}";
        }
        for (int i = 0; i < progress.Count; i++)
        {
            progress[i].text = $"{GameClient.Instance.UInfo.Progress.CurLevel + 1 + i}";
        }
        int levelIndex = GameClient.Instance.UInfo.Progress.CurLevel;
        comingSoon.SetActive(levelIndex + 1 > ConfigManager.OtherConfig.LevelMax);
        progressGroup.SetActive(levelIndex + 1 <= ConfigManager.OtherConfig.LevelMax);

        int lvlMode = levelIndex < ConfigManager.OtherConfig.LevelsMode.Length ? ConfigManager.OtherConfig.LevelsMode[levelIndex] : 0;
        if (levelIndex + 1 > ConfigManager.OtherConfig.LevelMax)
        {
            levelModeTxt.text = Localization.Get("ComingSoonLb");
        }
        else
        {
            if (levelIndex >= ConfigManager.OtherConfig.LevelsMode.Length)
            {
                levelModeTxt.text = GetLevelMode(0);
            }
            else
            {
                levelModeTxt.text = GetLevelMode(lvlMode);
            }
        }
        for (int i = 0; i < chairs.Length; i++)
        {
            chairs[i].SetActive(i == lvlMode);
        }
        playBtn.sprite = playSprites[lvlMode];
    }
    private string GetLevelMode(int tag)
    {
        switch (tag)
        {
            case 0:
                return Localization.Get("M_De");
            case 1:
                return Localization.Get("M_Kho");
            case 2:
                return Localization.Get("M_SieuKho");
            default:
                return Localization.Get("M_De");
        }
    }
    private void CheckAllFeatures()
    {
        if (!getAllFeatures)
        {
            getAllFeatures = true;
            allFeatures = this.GetComponentsInChildren<UIFeatureButton>(true);
        }
        for (int i = 0; i < allFeatures.Length; i++)
        {
            allFeatures[i].CheckUnlock();
        }
    }
    private void CheckShowPopupCanClaim()
    {
        CheckShowStoryFirstUnlock();
        CheckShowExtraLifeFirstUnlock();
        CheckShowRemoveAdPack();
        CheckShowDailyGiftFirstUnlock();
        CheckShowClaimExtraLife();
        CheckShowJackpotStreakUnlock();
        GamePopupManager.CallActionQueue();
    }
    private void CheckShowRemoveAdPack()
    {

    }
    private void CheckShowJackpotStreakUnlock()
    {
        TutorialManager.Instance.Tutorial_UnlockJackpotStreak();
    }
    private void CheckShowStoryFirstUnlock()
    {
        TutorialManager.Instance.Tutorial_UnlockStory();
    }
    private void CheckShowDailyGiftFirstUnlock()
    {
        TutorialManager.Instance.Tutorial_DailyGift();
    }
    private void CheckShowExtraLifeFirstUnlock()
    {
        TutorialManager.Instance.Tutorial_ExtraLife();
    }
    private void CheckShowClaimExtraLife()
    {
        int unlock = ConfigManager.OtherConfig.FeatureLevelRequires[FeatureType.ExtraLife.ToString()];
        int levelPlaying = GameClient.Instance.UInfo.Progress.CurLevel + 1;
        var life = GameClient.Instance.UInfo.GetCurrentMaterial(GameResource.ExtraLife);
        bool isOwned = life != null && life.Num >= 1;
        if (levelPlaying >= unlock && isOwned == false)
        {
            int level = GameClient.Instance.UInfo.GetLevelExtraLife();
            int levelRequire = ConfigManager.OtherConfig.ExtraLifeLevelRequire;

            if (level >= levelRequire)
            {
                
            }
        }
    }
    [UIDelegate]
    public void OnPlay()
    {
        bool canPlay = CheckTheLuc();
        if (canPlay)
        {
            LoadLevel();
        }
        else
        {
        }
    }
    [UIDelegate]
    public void OnCheat()
    {
    }
    [UIDelegate]
    public void OnStoryBoard()
    {
    }
    [UIDelegate]
    public void OnExtraLifeEvent()
    {
    }
    [UIDelegate]
    public void OnShopPress()
    {
    }
    [UIDelegate]
    public void OnDailyGift()
    {
    }
    [UIDelegate]
    public void OnTreasureClimb()
    {
        var maxLevel = ConfigManager.OtherConfig.TreasureLevel;
        var data = GameClient.Instance.UInfo.GetTreasureClimbData();

        var lastData = CacheGameData.Instance.treasureClimb;

        if(lastData != null && data.PlayerCount == 0)
        {
        }
        else
        {
            if (data == null || data.JoinTime < TimeUtils.Now.AddDays(-1) || data.Level > maxLevel || data.PlayerCount <= 0)
            {
            }
            else
            {
            }
        }
    }
}
