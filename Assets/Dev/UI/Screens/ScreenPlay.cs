using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Hiker.GUI;
using System.Security.Cryptography;
public class ScreenPlay : ScreenBase
{
    public static ScreenPlay ScreenPlayInstance;
    [SerializeField] private UICharacterViews characterViews;
    [SerializeField] private UIClueViews clueViews;
    [SerializeField] private UIHealthViews healthViews;
    [SerializeField] private UIUsingPowerup usingPowerup;
    private void Awake()
    {
        ScreenPlayInstance = this;
    }
    public override void OnActive()
    {
        base.OnActive();
        LoadNewGame();
    }
    public void InitCharacter(HashSet<string> characters)
    {
        foreach (var c in characters)
        {
            characterViews.AddCharacter(c);
        }
    }
    public void PlayOn(int life)
    {
        healthViews.SetData(life);
    }
    private void LoadNewGame()
    {
        characterViews.Clear();
        healthViews.SetData(2);
    }
    public void BreakHeat(Seat curSeat)
    {
        healthViews.BreakHeart(curSeat);
    }
    public void SelectCharacterByNameText(string name)
    {
        characterViews.SelectCharacterByNameText(name);
        LevelControl.LevelControlInstance.TweenCharacterClue(name);
        Utils.UISelectableVibration2();
    }
    public void SetSeatHolder(UICharacter c)
    {
        characterViews.SetSeatHolder(c);
    }
    public void LoadClues(ClueConfig config)
    {
        clueViews.SetData(config);
        characterViews.SetScrollViewVisibleItems();
        characterViews.SetScrollLeftSide();
    }
    private void CheckLevelComplete()
    {
        var clues = clueViews.uiClues;
        bool win = true;
        for (int i = 0; i < clues.Count; i++)
        {
            win = clues[i].Clue.ClueFinish();
            if (win == false)
            {
                break;
            }
        }
        if (win)
        {
            PopupTransition.Create(0, () =>
            {
                PopupEndGame.Create(true);
            }, false);
        }
    }
    public void SetCharacterClueDone(string name)
    {
        var clues = clueViews.uiClues;
        for (int i = 0; i < clues.Count; i++)
        {
            if (clues[i].Clue.Characters.Contains(name))
            {
                clues[i].Clue.SetCharacterDone(name);
                clues[i].SetClueFinish();
            }
        }
        CheckLevelComplete();
        clueViews.SortClues();
    }
    [UIDelegate]
    public void OnCheat()
    {
    }
    public float ZoomDef
    {
        get
        { 
            if (zoomDef == -1)
            {
                zoomDef = UIManager.UIManagerInstance.UICamera.orthographicSize;
            }
            return zoomDef;
        }
    }
    private float zoomDef = -1;
    private float zoomPre = 0;
    [UIDelegate]
    public void OnZoom(Slider slider)
    {
        //UIManager.UIManagerInstance.UICamera.orthographicSize = zoomDef - slider.value * 0.1f;
        if (zoomPre > slider.value)
        {
            MoveBackRootLevel(slider);
        }
        zoomPre = slider.value;
        SetZoom(ZoomDef - slider.value * 0.4f);
        LevelAreaSafe.GetBoundByZoom();
    }
    private void MoveBackRootLevel(Slider slider)
    {
        float p = slider.value / slider.maxValue;
        var root = LevelControl.LevelControlInstance.transform.parent;
        Vector3 r = root.position - Vector3.zero;
        float l = r.magnitude;
        l = l - l * p;
        r = r.normalized;
        root.position += r * (-1) * l;
    }
    public void SetZoomDef()
    {
        SetZoom(ZoomDef);
    }
    private void SetZoom(float zoom)
    {
        Camera.main.orthographicSize = zoom;
        UIManager.UIManagerInstance.UICamera.orthographicSize = zoom;
    }
    public void DoneSeatHideUI(string character)
    {
        characterViews.DoneSeatHideUI(character);
    }
    [UIDelegate]
    public void OnSetting()
    {
    }
    public void ShowUIUsePowerup(PowerUp powerUp)
    {
        usingPowerup.Using(powerUp);
    }
    public void HideUIUsePowerup()
    {
        usingPowerup.UnUsing();
    }
    public void ScrollClueViewToHead()
    {
        clueViews.ScrollToHead();
    }
}
