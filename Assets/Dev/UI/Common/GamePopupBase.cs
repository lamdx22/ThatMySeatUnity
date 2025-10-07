using Hiker.GUI;
using Hiker;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePopupBase : NetworkDataSync
{
    protected float timeDelayDestroy = 0;
    [SerializeField] protected Animator appearAnimator;
    [SerializeField] protected TweenAlpha appearTweenAlpha;

    protected static readonly int closeTrigger = Animator.StringToHash("Close");
    protected static readonly int openTrigger = Animator.StringToHash("Open");

    protected override void OnEnable()
    {
        base.OnEnable();
        if (appearAnimator != null)
        {
            appearAnimator.SetTrigger(openTrigger);
        }
    }

    protected override void OnDisable()
    {
        base.OnDisable();
    }

    [UIDelegate]
    public virtual void OnClose()
    {
        if (appearAnimator != null)
        {
            appearAnimator.SetTrigger(closeTrigger);
        }
        if (appearTweenAlpha) 
        {
            appearTweenAlpha.PlayReverse();
        }
        if (timeDelayDestroy > 0)
        {
            HikerUtils.DoAction(GamePopupManager.Instance, Hide, timeDelayDestroy, true);
        }
        else
        {
            Hide();
        }
        GamePopupManager.CallActionQueue();
    }

    protected virtual void Hide()
    {
        GamePopupManager.RemovePopup(this);
        Destroy(gameObject);
    }
}
