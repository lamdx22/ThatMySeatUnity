using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EraserPowerUp : PowerUpBase
{
    public override void StartAction()
    {
        base.StartAction();
        GameControl.GameControlInstance.ShowBlackPanel(true);
        UICharacterDragger.BlockInteractive = true;
        ScreenPlay.ScreenPlayInstance.ScrollClueViewToHead();
    }
    public override void EndAction()
    {
        base.EndAction();
        GameControl.GameControlInstance.ShowBlackPanel(false);
        UICharacterDragger.BlockInteractive = false;
    }
}
