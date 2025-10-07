using LitJson;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIClue : MonoBehaviour
{
    [SerializeField] private UIStoryText clueText;
    public UIStoryText Clue => clueText;
    [SerializeField] private GameObject[] completeClues;
    [SerializeField] private Color color1;
    [SerializeField] private Color color2;
    [SerializeField] private Image bg1;
    [SerializeField] private GameObject eraserButton;
    [SerializeField] private GameObject iconEraser;
    public int Index;
    public int SortPoint
    {
        get
        {
            return Index + (clueText.ClueFinish() ? 100 : 0);
        }
    }
    private void Start()
    {
        EraserPowerUp.Register(PowerUp.Eraser, startAction: SetEraserUsing, endAction: HideEraserUsing);
        HideEraserUsing();
    }
    public void SetData(string clue)
    {
        clueText.SetData(clue);
        for (int i = 0; i < completeClues.Length; i++)
        {
            completeClues[i].SetActive(false);
        }
    }
    public void SetClueFinish()
    {
        if (clueText.ClueFinish())
        {
            for (int i = 0; i < completeClues.Length; i++)
            {
                completeClues[i].SetActive(true);
            }
        }
    }
    [UIDelegate]
    public void OnFinishByPowerUp()
    {
        EraserPowerUp.EndActionCurrent();
        string log = "";
        foreach (var c in clueText.Characters)
        {
            Seat seat = LevelControl.LevelControlInstance.GetSeat(c);
            if (seat != null)
            {
                seat.ShowHolder(true);
                seat.SetAlpha(1);
                seat.ShowName(true);
                seat.CheckSeat(seat.Character);
            }
            log += c;
            ScreenPlay.ScreenPlayInstance.DoneSeatHideUI(c);
        }
        Debug.Log("eraser: " + log);
        EraserPowerUp.ConsumeMaterial();
    }
    private void SetEraserUsing()
    {
        if (clueText.ClueFinish()) return;
        eraserButton.SetActive(true);
        iconEraser.SetActive(true);
        int index = transform.GetSiblingIndex();
        if (index % 2 == 0)
        {
            bg1.color = color1;
        }
        else
        {
            bg1.color = color2;
        }
    }
    private void HideEraserUsing()
    {
        eraserButton.SetActive(false);
        iconEraser.SetActive(false);
        bg1.color = Color.white;
    }
    private void OnDestroy()
    {
        EraserPowerUp.UnRegister(PowerUp.Eraser, startAction: SetEraserUsing, endAction: HideEraserUsing);
    }
}
