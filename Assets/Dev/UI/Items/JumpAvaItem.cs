using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpAvaItem : MonoBehaviour
{
    [SerializeField] AvatarItem avatarItem;
    [SerializeField] GameObject winEmoji;
    [SerializeField] GameObject loseEmoji;

    public void SetRandomAvatar()
    {
        string ava = ConfigManager.avaConfig.GetRandomAva();
        string fr = ConfigManager.avaConfig.GetRandomFrame();
        avatarItem.SetInfo(ava, fr);
    }

    public void SetMainPlayerAvatar()
    {
        string ava = GameClient.Instance.UInfo.Display.Ava;
        string fr = GameClient.Instance.UInfo.Display.Fra;
        avatarItem.SetInfo(ava, fr);
    }

    public void ShowWinEmoji()
    {
        winEmoji.gameObject.SetActive(true);
    }

    public void ShowLoseEmoji()
    {
        loseEmoji.gameObject.SetActive(true);
    }
}
