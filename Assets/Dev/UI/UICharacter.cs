using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static UIManager;
using static GameControl;
using UnityEngine.UI;
using Unity.VisualScripting;

public class UICharacter : MonoBehaviour
{
    public string Character;
    [SerializeField] private TextMeshProUGUI nameTxt;
    private static float offetMove = 3f;
    private float timeMoveBack = 0.25f;
    [SerializeField] private AnimationCurve easeMoveBack;
    [SerializeField] private Canvas cavas;
    bool canDrag;
    public static UICharacter CharacterSelection;
    private Transform parent;
    bool isSited = false;
    public Image Avatar;
    //private static UICharacter isDragging = null;
    private void Start()
    {
        parent = transform.parent;
    }
    public void SetData(string name)
    {
        this.Avatar.gameObject.SetActive(false);
        this.Character = name;
        this.nameTxt.text = Localization.Get(name);
        isSited = false;
        Avatar.sprite = Resources.Load<Sprite>($"Character/{Character}");
        this.Avatar.gameObject.SetActive(true);
    }
    public void Tween()
    {
        transform.DOScale(Vector3.one * 1.2f, 0.15f);
        transform.DOScale(Vector3.one, 0.15f).SetDelay(0.15f);
        transform.DOScale(Vector3.one * 1.2f, 0.15f).SetDelay(0.3f);
        transform.DOScale(Vector3.one, 0.15f).SetDelay(0.45f);
    }
    float dragSpeed = 40;
    [UIDelegate]
    public void OnBeginDrag()
    {
        //if (isDragging != null && isDragging != this) return;
        if (isSited) return;
        //isDragging = this;
        canDrag = true;
        CharacterSelection = this;
        cavas.sortingOrder = 120;
        Utils.UISelectableVibration2();
        //transform.position = UIManagerInstance.GetWorldPosition() + Vector2.up * offetMove;
        transform.position = Vector2.MoveTowards(transform.position, UIManagerInstance.GetWorldPosition() + Vector2.up * (offetMove), Time.deltaTime * dragSpeed);

        //Debug.Log("UICharacter OnPointerDown");
    }
    [UIDelegate]
    public void OnDrag()
    {
        return;
        float y = UIManagerInstance.GetWorldPosition().y;
        y = y >= 0 ? y : 0;
        transform.position = Vector2.MoveTowards(transform.position, UIManagerInstance.GetWorldPosition() + Vector2.up * (offetMove + y * 0.8f), Time.deltaTime * 20);
    }
    public void OnDragger()
    {
        float y = UIManagerInstance.GetWorldPosition().y;
        y = y >= 0 ? y : 0;
        transform.position = Vector2.MoveTowards(transform.position, UIManagerInstance.GetWorldPosition() + Vector2.up * (offetMove + y * 0.8f), Time.deltaTime * dragSpeed);
    }
    [UIDelegate]
    public void OnPointerUp()
    {
        canDrag = false;
        cavas.sortingOrder = 110;
        HandleSeat();
        CharacterSelection = null;
        //Debug.Log("UICharacter OnPointerUp");
    }
    private void HandleSeat()
    {
        if (GameControlInstance.seatNearest != null)
        {
            Utils.UISelectableVibration2();
            GameControlInstance.seatNearest.ShowHolder(true);
            GameControlInstance.seatNearest.SetAlpha(1);
            if (GameControlInstance.seatNearest.CheckSeat(this.Character))
            {
                ScreenPlay.ScreenPlayInstance.SetSeatHolder(this);
                GameControlInstance.seatNearest.ShowName(true);
                DoneSeat();
                //isDragging = null;
            }
            else if (GameControlInstance.seatNearest.isEmpty && GameControlInstance.seatNearest.CheckSeat(this.Character) == false)
                //sai ghe
            {
                ScreenPlay.ScreenPlayInstance.BreakHeat(GameControlInstance.seatNearest);
                //show holder
                this.gameObject.SetActive(false);
                var seat = GameControlInstance.seatNearest;
                seat.ShowName(false);
                Utils.DoAction(GameClient.Instance, () =>
                {
                    // hide holder
                    this.gameObject.SetActive(true);
                    seat.ShowHolder(false);
                    seat.SetAlpha(0.6f);
                    transform.DOLocalMove(Vector3.zero, 0.4f).SetEase(easeMoveBack);
                    Utils.DoAction(this, () =>
                    {
                        //isDragging = null;
                    }, 0.4f);
                }, 1);
                
            }
            else
            {
                transform.DOLocalMove(Vector3.zero, 0.4f).SetEase(easeMoveBack);
                Utils.DoAction(this, () =>
                {
                    //isDragging = null;
                }, 0.4f);
            }
        }
        else
        {
            transform.DOLocalMove(Vector3.zero, 0.4f).SetEase(easeMoveBack);
            Utils.DoAction(this, () =>
            {
                //isDragging = null;
            }, 0.4f);
        }
    }
    public void DoneSeat()
    {
        ScreenPlay.ScreenPlayInstance.SetCharacterClueDone(this.Character);
        this.gameObject.SetActive(false);
        isSited = true;
        parent.gameObject.SetActive(false);
    }
}
