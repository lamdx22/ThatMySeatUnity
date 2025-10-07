using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;

public class UserDisplayItem : MonoBehaviour
{
    [SerializeField] private AvatarItem avatar;
    [SerializeField] private TMPro.TMP_Text lbName;
    [SerializeField] private TMPro.TMP_Text lbGID;
    [SerializeField] private TMPro.TMP_Text lbJoinDate;
    [SerializeField] private string lbGIDFormat = "#{0}";

    public void DisplayUserProfile()
    {
        var uInfo = GameClient.Instance.UInfo;

        string playerName = "Player";
        long gid = 0;
        string flag = "World";
        bool haveDisplayInfo = false;

        if (uInfo.Display != null)
        {
            if (string.IsNullOrEmpty(uInfo.Display.Name) == false)
            {
                playerName = uInfo.Display.Name;
                haveDisplayInfo = true;
            }
            if (string.IsNullOrEmpty(uInfo.Display.NA) == false)
            {
                flag = uInfo.Display.NA;
            }
        }

        playerName = ConfigManager.GetShortenName(playerName, 12);

        if (lbName)
        {
            lbName.text = playerName;
        }

        gid = uInfo.GID;

        if (lbGID)
        {
            if (gid > 0)
            {
                lbGID.text = string.Format(lbGIDFormat, gid % 10000);
            }
            else
            {
                lbGID.text = string.Empty;
            }
        }

        if (avatar != null)
        {
            avatar.SetInfo(uInfo.Display != null ? uInfo.Display.Ava : string.Empty,
                uInfo.Display != null ? uInfo.Display.Fra : string.Empty);
        }

        if (lbJoinDate)
        {
            if(uInfo.Gamer != null)
            {
                lbJoinDate.text = string.Format("{0}/{1}", uInfo.Gamer.RegisterTime.Month, uInfo.Gamer.RegisterTime.Year);
            }
            else
            {
                lbJoinDate.text = string.Empty;
            }
        }
    }
}
