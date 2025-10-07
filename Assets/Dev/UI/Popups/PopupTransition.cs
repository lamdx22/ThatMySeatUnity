using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine;
using Spine.Unity;
public class PopupTransition : GamePopupBase
{
    public static PopupTransition Instance;
    [SerializeField] private SkeletonGraphic skeletonGraphic;
    [SerializeField] private Color[] Colors;
    public static void Create(int levelMode, System.Action closeDone, bool autoOpen = true)
    {
        if (Instance != null)
            return;
        Instance = GamePopupManager.Create<PopupTransition>("PopupTransition");
        Instance.Init(levelMode, closeDone, autoOpen);
    }
    private void Init(int levelMode, System.Action closeDone, bool autoOpen = true)
    {
        skeletonGraphic.color = Colors[levelMode];
        skeletonGraphic.AnimationState.SetAnimation(0, "In", false);
        Utils.DoAction(this, () =>
        {
            closeDone();
            if (autoOpen)
            {
                skeletonGraphic.AnimationState.SetAnimation(0, "out", false);
            }
        }, 1);
        if (autoOpen)
        {
            Utils.DoAction(this, () =>
            {
                OnClose();
            }, 2);
        }
    }
}
