using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using static UIManager;
[System.Serializable]
public class Seat : MonoBehaviour
{
    public string Character;
    public GameObject Holder;
    public bool isEmpty;
    [HideInInspector] public bool canDesign = true;
    public SpriteRenderer AvaSpriteRenderer;
    [SerializeField] private TextMeshPro nameLb;
    [SerializeField] private GameObject nameGroup;
    [SerializeField] private Transform emojiGroup;
    public Transform EmojiGroup => emojiGroup;
    [SerializeField] private GameObject hintGroup;
    [SerializeField] private AvaAnimControl avaAnim;
    [SerializeField] private PrefabSelector emojiSelector;
    private bool isEmojiPlaying = false;
    public bool isTrap;
    Vector3 start;
    // for Design
    public void DongBoCharacter()
    {
        var old = Holder.GetComponent<SpriteRenderer>();
        AvaSpriteRenderer.sprite = old.sprite;
        AvaSpriteRenderer.color = old.color;
        //
        if (AvaSpriteRenderer.sprite != null)
        {
            Character = AvaSpriteRenderer.sprite.name;
        }
        else
        {
            Character = "";
        }
    }
    private void Start()
    {
        if (AvaSpriteRenderer.sprite != null)
        {
            Character = AvaSpriteRenderer.sprite.name;
            isTrap = false;
        }
        else
        {
            Character = "";
            isTrap = true;
        }
        if (isEmpty)
        {
            ShowHolder(false);
        }
        ShowName(isEmpty == false);
        start = Holder.transform.localScale;
        nameLb.text = Character;
        if (isTrap == false)
        {
            HintPowerUp.Register(
                PowerUp.Hint,
                startAction: StartHint,
                endAction: EndHint
            );
        } 
    }
    private void StartHint()
    {
        ShowHint(true);
    }
    private void EndHint()
    {
        ShowHint(false);
    }
    public bool CheckSeat(string characterCur)
    {
        if (this.Character.Equals(characterCur))
        {
            isEmpty = false;
            ShowEmoji(true);
            GameSoundManager.instance.PlayCharacterCorrectSound();
            LoadHolderSpriteCorrect();
            TutorialManager.Instance.Complete_Tutorial1();
            return true;
        }
        if (isEmpty)
        {
            ShowEmoji(false);
            GameSoundManager.instance.PlayCharacterIncorrectSound();
        }
        return false;
    }
    private void LoadHolderSpriteCorrect()
    {
        if (AvaSpriteRenderer)
        {
            AvaSpriteRenderer.sprite = Resources.Load<Sprite>($"Character/{Character}");
        }
    }
    public void ShowHolder(bool f, Sprite s = null)
    {
        if (isEmpty && isEmojiPlaying == false)
        {
            Holder.SetActive(f);
            if (s != null)
            {
                SetHolderSprite(s);
            }
        }
    }
    public void ShowName(bool f)
    {
        nameGroup.SetActive(f);
    }
    private void SetHolderSprite(Sprite s)
    {
        AvaSpriteRenderer.sprite = s;
    }
    public void TweenCharacter()
    {
        Holder.transform.DOScale(start + Vector3.one * 0.05f, 0.15f);
        Holder.transform.DOScale(start, 0.15f).SetDelay(0.15f);
        Holder.transform.DOScale(start + Vector3.one * 0.05f, 0.15f).SetDelay(0.3f);
        Holder.transform.DOScale(start, 0.15f).SetDelay(0.45f);
    }
    public void SetAlpha(float a)
    {
        var color = AvaSpriteRenderer.color;
        color.a = a;
        AvaSpriteRenderer.color = color;
    }
    public void ShowEmoji(bool correct)
    {
        if (isEmojiPlaying) return;
        isEmojiPlaying = true;
        int i = Random.Range(1, 7);
        string codeName = "";
        if (correct)
        {
            codeName = $"Correct_Emoji_{i}";
        }
        else
        {
            codeName = $"Wrong_Emoji_{i}";
        }
        GameObject pref = emojiSelector.GetPrefabByName(codeName);
        var emoji = Instantiate(pref);
        emoji.transform.SetParent(AvaSpriteRenderer.transform);
        emoji.transform.localPosition = Vector3.zero;
        Utils.DoAction(this, () =>
        {
            Destroy(emoji);
            isEmojiPlaying = false;
        }, 0.8f);
        /*if (correct == false)
        {
            GameObject b = emojiSelector.GetPrefabByName("BrokenHeart");
            var fx = Instantiate(b, emojiGroup);
            Utils.DoAction(this, () =>
            {
                Destroy(fx);
            }, 1);
        }*/
    }
    public void ShowHint(bool f)
    {
        if (isEmpty)
            hintGroup.SetActive(f);
    }
    private void OnDestroy()
    {
        HintPowerUp.UnRegister(
            PowerUp.Hint,
            startAction: StartHint,
            endAction: EndHint
         );
    }
    public void TriggerAnimRelax()
    {
        avaAnim.TriggerIdle2();
    }

    private const string emojiVictory = "Correct_Emoji_3";
    public void TriggerAnimVictory()
    {
        GameObject pref = emojiSelector.GetPrefabByName(emojiVictory);
        var emoji = Instantiate(pref);
        emoji.transform.SetParent(AvaSpriteRenderer.transform);
        emoji.transform.localPosition = Vector3.zero;
        avaAnim.TriggerVictory();
    }
}
