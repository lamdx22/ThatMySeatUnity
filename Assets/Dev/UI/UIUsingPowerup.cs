using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIUsingPowerup : MonoBehaviour
{
    [SerializeField] private Animation anim;
    [SerializeField] private TextMeshProUGUI textDes;
    [SerializeField] private Image icon;
    [SerializeField] private List<Sprite> sprites;
    private const string animOpen = "PopupUsingPowerup";
    private const string animClose = "PopupUsingPowerupClose";
    private bool isUsing = false;

    public void Using(PowerUp powerUp)
    {
        if (isUsing) return; 
        isUsing = true;
        anim.Play(animOpen);
        icon.sprite = sprites[(int)powerUp];
        textDes.text = Localization.Get($"Use_{powerUp.ToString()}" );
    }
    public void UnUsing()
    {
        if (!isUsing) return;
        isUsing = false;
        anim.Play(animClose);
    }
}
