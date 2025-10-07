using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
[System.Serializable]
public class SeatDesign : MonoBehaviour
{
    [HideInInspector]
    public bool isClue = true;
    public string CharacterClueNameAvailable
    {
        get
        {
            return Seat.Character;
        }
        set
        {
            Seat.Character = value;
        }
    }
    public string Character
    {
        get
        {
            return Seat.Character;
        }
        set
        {
            Seat.Character = value;
        }
    }
    public SpriteRenderer Holder;
    public Seat Seat;
    public void Awake()
    {
        isClue = true;
        Seat = gameObject.GetComponent<Seat>();
        Holder = Seat.AvaSpriteRenderer.GetComponent<SpriteRenderer>();
    }
    public void ChangeHolder()
    {
        if (isClue)
        {
            Holder.color = new Color(Holder.color.r, Holder.color.g, Holder.color.b, 1);
            Holder.gameObject.SetActive(true);
            //Seat.isEmpty = false;
        }
        else
        {
            Holder.color = new Color(Holder.color.r, Holder.color.g, Holder.color.b, 0.6f);
            Holder.gameObject.SetActive(false);
            //Seat.isEmpty = true;
        }
    }
}
