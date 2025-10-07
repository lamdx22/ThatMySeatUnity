using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Hiker.GUI;
using Hiker.Util;
using TMPro;
using DG.Tweening;

public class SpawnResourceController : MonoBehaviour
{
    [SerializeField] private FlyResource flyGold;
    [SerializeField] private FlyResource flyTheLuc;

    [SerializeField] private List<FlyResource> flyTools;

    [SerializeField] private Vector2 spawnRange;
    [SerializeField] private Vector2 startScale;

    public static SpawnResourceController instance;

    public static void SyncRectTransformPosWithOtherInScreenSpace(Transform tran, Transform refTran, Camera cam)
    {
        var rectParent = tran.GetComponentInParent<Canvas>().GetComponent<RectTransform>();

        var screenPos = RectTransformUtility.WorldToScreenPoint(cam, refTran.position);
        RectTransformUtility.ScreenPointToWorldPointInRectangle(rectParent, screenPos, cam, out Vector3 wPos);
        tran.position = wPos;
    }

    private Vector3 VerifyPosOnScreen(Transform target)
    {
        Vector3 pos = target.position;

        var canvas = target.GetComponentInParent<Canvas>();

        if (canvas && canvas.rootCanvas.worldCamera && canvas.rootCanvas.renderMode == RenderMode.ScreenSpaceCamera)
        {
            var rect = canvas.GetComponent<RectTransform>();
            var screenPos = RectTransformUtility.WorldToScreenPoint(canvas.rootCanvas.worldCamera, pos);

            RectTransformUtility.ScreenPointToWorldPointInRectangle(rect, screenPos,
                GetComponentInParent<Canvas>().rootCanvas.worldCamera,
                out pos);
        }

        return pos;
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            return;
        }
        instance = this;
    }

    private GameObject SpawnObject(FlyResource prefab)
    {
        var pos = new Vector3(
            Random.Range(spawnRange.x, spawnRange.x),
            Random.Range(spawnRange.y, spawnRange.y), 0);

        var flyObj = ObjectPoolManager.Spawn(prefab.gameObject, transform.TransformPoint(pos), Quaternion.identity, transform);

        flyObj.transform.localScale = Vector3.one * Random.Range(startScale.x, startScale.y);
        return flyObj;
    }
    public GameObject SpawnObjectAtPos(FlyResource prefab, Transform spawnPos)
    {
        var pos = VerifyPosOnScreen(spawnPos) + new Vector3(
            Random.Range(spawnRange.x, spawnRange.x),
            Random.Range(spawnRange.y, spawnRange.y), 0);

        var flyObj = ObjectPoolManager.Spawn(prefab.gameObject, transform.TransformPoint(pos), Quaternion.identity, transform);
        flyObj.transform.localScale = Vector3.one * Random.Range(startScale.x, startScale.y);
        return flyObj;
    }

    public GameObject SpawnObjectAtPos(FlyResource prefab, Transform spawnPos, Transform target = null)
    {
        var pos = VerifyPosOnScreen(spawnPos);

        var flyObj = ObjectPoolManager.Spawn(prefab.gameObject, transform.TransformPoint(pos), Quaternion.identity, transform);
        if (target != null) 
        {
            flyObj.GetComponent<FlyResource>().SetTarget(target);
            flyObj.GetComponent<FlyResource>().enabled = true;
        } 
        flyObj.transform.localScale = Vector3.one;
        flyObj.gameObject.SetActive(true);
        return flyObj;
    }

    public void SpawnPhanThuongBayLen(GameObject prefab, Transform spawnPos, Transform parent = null, 
        float flyTime = 1f, float scaleTime = 1f, System.Action doneAction = null, string codeNameReward = null)
    {
        if (prefab != null)
        {
            var item = ObjectPoolManager.SpawnAutoUnSpawn(prefab, flyTime + scaleTime + 0.1f, spawnPos);
            item.gameObject.SetActive(false);
            item.transform.localScale = Vector3.one;
            item.transform.localPosition = Vector3.zero;
            item.transform.localRotation = Quaternion.identity;

            if (string.IsNullOrEmpty(codeNameReward) == false)
            {
                var re = item.GetComponent<PhanThuongItem>();
                if (re != null)
                {
                    re.SetPhanThuong(codeNameReward, 0);
                }
            }

            if(parent == null) parent = transform;
            item.transform.SetParent(parent.transform);

            item.gameObject.SetActive(true);
            var curY = item.transform.localPosition.y;
            item.transform.DOLocalMoveY(curY + 200f, flyTime).SetEase(Ease.OutCubic).OnComplete(() =>
            {
                item.transform.DOScale(0, scaleTime).OnComplete(() =>
                {
                    doneAction?.Invoke();
                });
            });
        }
    }

    int flyGoldNum = 0;
    int curFlyGold = 0;
    public void SpawnGold(long money)
    {
        ResourceBar.instance?.goldDisplay?.DelaySync(true);
        flyGoldNum = flyGold.FlyItemMaxCount;
        curFlyGold = 0;
        if (money <= flyGoldNum)
        {
            flyGoldNum = (int)money;
            for (int i = 0; i < money; ++i)
            {
                var gold = SpawnObject(flyGold);
                gold.gameObject.SetActive(true);
                gold.GetComponent<FlyResource>().Value = 1;
            }
        }
        else
        {
            var oneGold = money / flyGoldNum;
            for (int i = 0; i < flyGoldNum; ++i)
            {
                var gold = SpawnObject(flyGold);
                gold.gameObject.SetActive(true);

                if (i == 0)
                {
                    var pad = money % flyGoldNum;
                    gold.GetComponent<FlyResource>().Value = oneGold + pad;
                }
                else
                {
                    gold.GetComponent<FlyResource>().Value = oneGold;
                }
            }
        }
    }

    [GUIDelegate]
    public void PlusGold(long add)
    {
        curFlyGold++;
        if (curFlyGold >= flyGoldNum)
        {
            ResourceBar.instance?.goldDisplay?.DelaySync(false);
            ResourceBar.instance?.goldDisplay?.SyncNetworkData();
        }
        else
        {
            ResourceBar.instance?.goldDisplay?.UpdateValue(ResourceBar.instance.goldDisplay.CurVal + add);
        }
    }

    public void ShakePlayButton()
    {
        //if (GUIManager.Instance.CurrentScreen == "Main" &&
        //    ScreenMain.instance && ScreenMain.instance.groupHome &&
        //    ScreenMain.instance.groupHome.gameObject.activeSelf)
        //{
        //    ScreenMain.instance.groupHome.ShakePlayBtn();
        //}
    }

    public void OnFinishedFlyPowerUp(string powerUp)
    {
        //if (GUIManager.Instance.CurrentScreen == "Level" &&
        //    ManChoiUI.instance &&
        //    ManChoiUI.instance.gameObject.activeSelf)
        //{
        //    var matInfo = ManChoiUI.instance.GetPowerUpInfoUI(powerUp);
        //    if (matInfo != null)
        //    {
        //        matInfo.SetNum(matInfo.CurNum + 1);
        //    }
        //}
    }

    public void SpawnPowerUps(string name, long number)
    {
        var prefab = flyTools.Find(e => e.name == name);
        if(prefab != null)
        {
            var maxItem = Mathf.Min(number, prefab.FlyItemMaxCount);
            for(int i = 0; i < maxItem; ++i)
            {
                var item = SpawnObject(prefab);
                item.gameObject.SetActive(true);

                //if (GUIManager.Instance.CurrentScreen == "Level" && ManChoiUI.instance != null)
                //{
                //    switch (name)
                //    {
                //        case ConfigManager.PowerUp_MayHut:
                //        case ConfigManager.PowerUp_GauXuc:
                //        case ConfigManager.PowerUp_Quat:
                //        case ConfigManager.PowerUp_Sung:
                //            foreach (var p in ManChoiUI.instance.powerUpPos)
                //            {
                //                if (p != null && p.name == name)
                //                {
                //                    item.GetComponent<FlyResource>().SetTarget(p);
                //                    break;
                //                }
                //            }
                //        break;
                //        default:
                //            break;
                //    }
                //}
                //else
                {
                    item.GetComponent<FlyResource>().SetTarget(prefab.FlyingTarget);
                }
            }
        }
    }

    public void SpawnTimeBooster(string name, long seconds)
    {
        var prefab = flyTools.Find(e => e.name == name);
        if (prefab != null)
        {
            var maxItem = 1;
            for (int i = 0; i < maxItem; ++i)
            {
                var item = SpawnObject(prefab);
                item.gameObject.SetActive(true);
                item.GetComponent<PhanThuongItem>().SetPhanThuong(name, seconds);
            }
        }
    }
}
