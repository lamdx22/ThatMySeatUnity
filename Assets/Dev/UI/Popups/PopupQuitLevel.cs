using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class PopupQuitLevel : GamePopupBase
{
    private const string loseExtraLife = "PopupQuitLevel_LoseExtraLife";
    private const string loseEnergy = "PopupQuitLevel_LoseEnergy";
    private const string loseJackpot = "PopupQuitLevel_LoseJackpotStreak";
    private bool isLoseJackpotStreak;
    private bool isLoseExtraLife;
    [SerializeField] private Animation anim;
    [SerializeField] private TextMeshProUGUI warningLb;
    public Queue<string> warningQueue = new Queue<string>();
    public static void Create()
    {
        var popup = GamePopupManager.Create<PopupQuitLevel>("PopupQuitLevel");
        popup.SetData();
    }
    private void SetData()
    {
        isLoseJackpotStreak = CheckLoseJackpotStreak();
        isLoseExtraLife = CheckLoseExtraLife();
        if (isLoseJackpotStreak)
        {
            warningQueue.Enqueue(loseJackpot);
        }
        if (isLoseExtraLife)
        {
            warningQueue.Enqueue(loseExtraLife);
        }
        warningQueue.Enqueue(loseEnergy);
        Show();
    }
    private void Show()
    {
        string animName = warningQueue.Dequeue();
        Debug.Log(animName);
        anim.Play(animName);
        warningLb.text = Localization.Get(animName);
    }
    private bool CheckLoseExtraLife()
    {
        var m = GameClient.Instance.UInfo.GetCurrentMaterial(GameResource.ExtraLife);
        if (m != null && m.Num > 0)
        {
            return true;
        }
        return false;
    }
    private bool CheckLoseJackpotStreak()
    {
        var treasureClimbData = GameClient.Instance.UInfo.GetTreasureClimbData();
        if (treasureClimbData != null)
        {
            var maxLevel = ConfigManager.OtherConfig.TreasureLevel;
            if (treasureClimbData.Level < maxLevel
                && treasureClimbData.JoinTime > TimeUtils.Now.AddDays(-1)
                && treasureClimbData.PlayerCount > 0)
            {
                return true;
            }
        }
        return false;
    }
    [UIDelegate]
    public void OnQuit()
    {
        if (warningQueue.Count <= 0)
        {
            if (isLoseExtraLife)
            {
                GameClient.Instance.UInfo.AddMaterial(GameResource.ExtraLife, -1);
            }

            var gttg = GameClient.Instance.UInfo.ListGTTGs.Find(e => e.Name == GameResource.TheLucName);
            if (gttg != null && gttg.Val > 0)
            {
                GameClient.Instance.UInfo.AddGTTG(GameResource.TheLucName, -1);
                GameClient.Instance.SaveUserInfo();
                GameClient.Instance.OnUpdateUserInfo();
            }

            PopupEndGame.Create(false);
            base.OnClose();
        }
        else
        {
            Show();
        }
    }
    [UIDelegate]
    public void OnStay()
    {
        base.OnClose();
    }
}
