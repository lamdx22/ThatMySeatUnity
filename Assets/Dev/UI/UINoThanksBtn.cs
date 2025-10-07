using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UINoThanksBtn : MonoBehaviour
{
    [SerializeField] private GameObject thanksBtn;
    
    private void Start()
    {
        thanksBtn.SetActive(false);
        Utils.DoAction(this, Show, 1.4f);
    }
    private void Show()
    {
        thanksBtn.SetActive(true);
    }
}
