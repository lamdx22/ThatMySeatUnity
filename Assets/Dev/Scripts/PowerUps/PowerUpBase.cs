using DG.Tweening;
using Hiker.GUI;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public enum PowerUp
{
    Hint = 0,
    Eraser,
}
public class PowerUpBase : NetworkDataSync, IPowerUp
{
    public bool Active = false;
    [SerializeField] protected PowerUp codeName;
    [SerializeField] protected Animation anim;
    [SerializeField] protected GameObject icon;
    [SerializeField] protected GameObject closeBtn;
    [SerializeField] protected GameObject addBtn;
    [SerializeField] protected TextMeshProUGUI numLb;
    protected static Dictionary<PowerUp, Action> _startAction = new Dictionary<PowerUp, Action>();
    protected static Dictionary<PowerUp, Action> _endAction = new Dictionary<PowerUp, Action>();
    protected static PowerUpBase current;
    protected string codeNameStr;
    protected override void OnEnable()
    {
        base.OnEnable();
        if (string.IsNullOrEmpty(codeNameStr))
        {
            codeNameStr = codeName.ToString();
        }
        SyncNetworkData();
    }
    public override void SyncNetworkData()
    {
        SetNum();
    }
    protected void SetNum()
    {
        numLb.gameObject.SetActive(true);
        addBtn.SetActive(false);
        numLb.gameObject.SetActive(false);
    }
    public static void Register(PowerUp codeName, Action startAction, Action endAction)
    {
        if (_startAction == null)
        {
            _startAction = new Dictionary<PowerUp, Action>();
        }
        if (_endAction == null)
        {
            _endAction = new Dictionary<PowerUp, Action>();
        }
        if (startAction != null)
        {
            if (_startAction.ContainsKey(codeName) == false)
            {
                Action action = null;
                _startAction.Add(codeName, action);
            }
            _startAction[codeName] += startAction;
        }
        if (endAction != null)
        {
            if (_endAction.ContainsKey(codeName) == false)
            {
                Action action = null;
                _endAction.Add(codeName, action);
            }
            _endAction[codeName] += endAction;
        }
    }
    public static void UnRegister(PowerUp codeName, Action startAction, Action endAction)
    {
        
        if (startAction != null)
        {
            _startAction[codeName] -= startAction;
        }
        if (endAction != null)
        {
            _endAction[codeName] -= endAction;
        }
    }
    [UIDelegate]
    public virtual void OnThisClick()
    {
        if (addBtn.activeSelf)
        {
            
            return;
        }
        Active = !Active;
        if (Active)
        {
            StartAction();
        }
        else
        {
            EndAction();
        }
    }
    public virtual void DoAction()
    {

    }

    public virtual void EndAction()
    {
        _endAction[codeName]?.Invoke();
        anim.Stop();
        icon.transform.DOLocalMove(Vector3.zero, 0.3f);
        ScreenPlay.ScreenPlayInstance.HideUIUsePowerup();
        closeBtn.SetActive(false);
    }

    public virtual void StartAction()
    {
        if (current != null && current.codeName != this.codeName) EndActionCurrent();
        current = this;
        _startAction[codeName]?.Invoke();
        anim.Play();
        ScreenPlay.ScreenPlayInstance.ShowUIUsePowerup(codeName);
        closeBtn.SetActive(true);
    }
    public static void EndActionCurrent()
    {
        current.Active = false;
        current.EndAction();
        ScreenPlay.ScreenPlayInstance.HideUIUsePowerup();
    }
    public static void ConsumeMaterial()
    {
        
    }
}
