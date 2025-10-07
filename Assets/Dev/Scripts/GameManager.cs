using Hiker.GUI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GameMode
{
    Campaign,
    Story,
}
public class GameManager : MonoBehaviour
{
    public static GameManager GameManagerInstance;
    [SerializeField] private Transform levelRoot;
    public Transform LevelRoot => levelRoot;
    public GameMode GameMode;
    public string ShortStoryNameCurrent;
    private void Awake()
    {
        GameManagerInstance = this;
    }
    private void Start()
    {
        Vibration.Init();
        LoadLevel();
    }
    public static void LoadLevel()
    {
        GameScreenManager.OpenScreen(ScreenType.ScreenPlay);
        LevelControl.LevelControlInstance.OnStart();
    }
    public static bool CheckTheLuc()
    {
        bool canPlay = false;
        var theLucUnlimit = GameClient.Instance.UInfo.GetCurrentMaterial(GameResource.TheLucUnlimit);
        if (theLucUnlimit != null && theLucUnlimit.Num > 0)
        {
            canPlay = true;
        }
        else
        {
            var gttg = GameClient.Instance.UInfo.ListGTTGs.Find(e => e.Name == GameResource.TheLucName);
            if (gttg != null && gttg.Val > 0)
            {
                canPlay = true;
            }
        }
        return canPlay;
    }
}
