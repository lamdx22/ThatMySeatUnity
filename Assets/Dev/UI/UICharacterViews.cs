using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class UICharacterViews : MonoBehaviour
{
    public Dictionary<string, UICharacterSlot> uiCharacters = new Dictionary<string, UICharacterSlot>();
    public List<string> CharacterNames = new List<string>();
    [SerializeField] private UICharacterSlot characterSlotPrefab;
    [SerializeField] private Transform grid;
    [SerializeField] private Transform seatHolders;
    [SerializeField] private UICharacterScrollViewVisibleItems uiCharacterScrollViewVisibleItems;
    [SerializeField] private ScrollRect scrollRect;

    public void SetScrollViewVisibleItems()
    {
        uiCharacterScrollViewVisibleItems.SetData();
    }
    public void Clear()
    {
        uiCharacters.Clear();
        CharacterNames.Clear();
        grid.DestroyChildTranform();
        seatHolders.DestroyChildTranform();
    }
    public void AddCharacter(string name)
    {
        if (CharacterNames.Exists(e => e.Equals(name))) return;
        CharacterNames.Add(name);
        InitUICharacter(name);
    }
    private void InitUICharacter(string name)
    {
        UICharacterSlot slot = Instantiate(characterSlotPrefab, grid);
        slot.SetData(name);
        uiCharacters.Add(name, slot);
    }
    public void SelectCharacterByNameText(string name)
    {
        if (uiCharacters.ContainsKey(name) == false) return;
        List<int> visiable = uiCharacterScrollViewVisibleItems.GetVisibleItems();
        visiable = visiable.OrderBy(a => a).ToList();
        int index = uiCharacters[name].transform.GetSiblingIndex();
        bool inside = visiable.Exists(e => e == index);
        if (inside == false)
        {
            index = visiable[visiable.Count/2];
            uiCharacters[name].transform.SetSiblingIndex(index);
        }
        uiCharacters[name].UICharacter.Tween();
    }
    public void SetSeatHolder(UICharacter c)
    {
        c.transform.parent = seatHolders;
    }
    public void DoneSeatHideUI(string character)
    {
        if (uiCharacters.ContainsKey(character) == false) return;
        var uiCharacter = uiCharacters[character].UICharacter;
        ScreenPlay.ScreenPlayInstance.SetSeatHolder(uiCharacter);
        uiCharacter.DoneSeat();
    }
    public void SetScrollLeftSide()
    {
        // Cuộn về bên trái (0 là cực trái, 1 là cực phải)
        scrollRect.horizontalNormalizedPosition = 0;
    }
}
