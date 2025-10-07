using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UIGadgetSideAnimate : MonoBehaviour
{
    [SerializeField] private DOTweenAnimation[] tweens;
    public void Play()
    {
        for (int i = 0; i < tweens.Length; i++)
        {
            tweens[i].DORestart();
            //tweens[i].DOPlayForward();
        }
    }
}
