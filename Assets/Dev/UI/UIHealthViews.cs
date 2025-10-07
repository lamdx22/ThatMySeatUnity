using Hiker.Networks.Data;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
// ReSharper disable All

public class UIHealthViews : MonoBehaviour
{
    public int Heal = 3;
    private int extraLife;
    [SerializeField] private RectTransform rectTransform;
    [SerializeField] private Transform grid;
    public List<UILife> uiLifes = new List<UILife>();
    [SerializeField] private UILife prefab;
    [SerializeField] private Transform layerOnTop;
    public void SetData(int healDefault)
    {
        layerOnTop.DestroyChildTranform();
        for (int i = 0; i < uiLifes.Count; i++)
        {
            Destroy(uiLifes[i].gameObject);
        }
        uiLifes.Clear();
        //grid.DestroyChildTranform();
        GetExtraLife();
        Heal = healDefault + extraLife;
        rectTransform.sizeDelta = new Vector2(110 + (Heal - 1) * 64, rectTransform.sizeDelta.y);
        for (int i = 0; i < healDefault; i++)
        {
            UILife ui = Instantiate(prefab, grid);
            ui.SetData(live: true, isExtraLife: false);
            uiLifes.Add(ui);
        }
        for (int i = 0; i < extraLife; i++)
        {
            UILife ui = Instantiate(prefab, grid);
            ui.SetData(live: true, isExtraLife: true);
            uiLifes.Add(ui);
        }
    }
    private void GetExtraLife()
    {
        extraLife = 0;
        MaterialData el = GameClient.Instance.UInfo.GetCurrentMaterial(GameResource.ExtraLife);
        if (el != null && el.Num > 0)
        {
            extraLife = (int)el.Num;
        }
    }
    public void BreakHeart(Seat curSeat)
    {
        Heal--;
        for (int i = 0; i < uiLifes.Count; i++)
        {
            if (uiLifes[i].Live)
            {
                uiLifes[i].Live = false;
                /*if (uiLifes[i].isExtraLife)
                {
                    GameClient.Instance.UInfo.AddMaterial(GameResource.ExtraLife, -1);
                    GameClient.Instance.SaveUserInfo();
                }*/
                HealthFly(curSeat, uiLifes[i]);
                break;
            }
        }
        if (Heal <= 0)
        {
            PopupEndGame.Create(false);
        }
    }

    private void HealthFly(Seat curSeat, UILife target)
    {
        var go = Instantiate(prefab, layerOnTop);
        go.transform.position = curSeat.EmojiGroup.position;
        go.gameObject.SetActive(true);
        go.transform.DOMove(target.transform.position, 0.6f);
        go.SetData(target.isExtraLife);
        Utils.DoAction(UIManager.UIManagerInstance, () =>
        {
            go.gameObject.SetActive(false);
            target.TweenAlpha(0, 1, 0.3f);
            target.TweenScale(1, 1.1f, 0.5f);
            //Destroy(go.gameObject, 0.2f);
        }, 0.6f);
    }
    public int HeartCountLeft()
    {
        return Heal;
    }
}
