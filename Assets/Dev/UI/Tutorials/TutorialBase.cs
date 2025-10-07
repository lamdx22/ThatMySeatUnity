using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TutorialBase : MonoBehaviour
{
    [SerializeField] private GameObject handObject;
    public virtual void Begin()
    {
        this.gameObject.SetActive(true);
    }
    public virtual void Complete()
    {
        this.gameObject.SetActive(false);
    }
}
