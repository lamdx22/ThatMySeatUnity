using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameControl : MonoBehaviour
{
    public static GameControl GameControlInstance;
    Collider2D[] seatCollisions;
    [SerializeField] private LayerMask seatLayer;
    [SerializeField] private GameObject blackPanel;
    public Seat seatNearest;
    private void Awake()
    {
        GameControlInstance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        seatCollisions = new Collider2D[20];
    }
    private void FixedUpdate()
    {
        if (UICharacter.CharacterSelection != null)
        {
            ResetSeatCollision();
            if (Physics2D.OverlapCircleNonAlloc(
                UICharacter.CharacterSelection.transform.position,
                0.5f,
                seatCollisions,
                seatLayer) > 0)
            {
                HandleSeatCollision();
            }
            else
            {
                if (seatNearest != null)
                {
                    seatNearest.ShowHolder(false);
                    seatNearest = null;
                }
            }
        }
        else
        {
            if (seatNearest != null)
            {
                seatNearest.ShowHolder(false);
                seatNearest = null;
            }
        }

    }
    private void LateUpdate()
    {
        if (UICharacter.CharacterSelection)
        {
            UICharacter.CharacterSelection.OnDragger();
        }
    }
    private void ResetSeatCollision()
    {
        for (int i = 0; i < seatCollisions.Length; i++)
        {
            seatCollisions[i] = null;
        }
    }
    private void HandleSeatCollision()
    {
        float nearest = float.MaxValue;
        Seat s = null;
        for (int i = 0; i < seatCollisions.Length; i++)
        {
            if (seatCollisions[i] != null)
            {
                Vector2 r = UICharacter.CharacterSelection.transform.position - seatCollisions[i].transform.position;
                float m = r.sqrMagnitude;
                if (m < nearest)
                {
                    nearest = m;
                    s = seatCollisions[i].GetComponent<Seat>();
                }
            }
        }
        if (s != null && seatNearest != s)
        {
            if (seatNearest != null)
            {
                seatNearest.ShowHolder(false);
            }
            seatNearest = s;
        }
        if (seatNearest != null && seatNearest.isEmpty)
        {
            seatNearest.ShowHolder(true, UICharacter.CharacterSelection.Avatar.sprite);
        }
    }
    public void ShowBlackPanel(bool f)
    {
        blackPanel.SetActive(f);
    }
}
