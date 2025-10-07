using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class HintPowerUp : PowerUpBase
{
    Collider2D[] seatCollisions;
    [SerializeField] private LayerMask seatLayer;
    private Camera mainCamera;
    private void Start()
    {
        mainCamera = Camera.main;
        seatCollisions = new Collider2D[5];
    }
    public override void DoAction()
    {
        if (Active)
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (Utils.IsPointerOverUI())
                {
                    EndActionCurrent();
                    return;
                }
                ResetSeatCollision();
                var pos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
                if (Physics2D.OverlapCircleNonAlloc(
                pos,
                0.5f,
                seatCollisions,
                seatLayer) > 0)
                {
                    float nearest = float.MaxValue;
                    Seat seat = null;
                    for (int i = 0; i < seatCollisions.Length; i++)
                    {
                        if (seatCollisions[i] != null)
                        {
                            Seat s = seatCollisions[i].GetComponent<Seat>();
                            Vector2 r = pos - s.transform.position;
                            float m = r.sqrMagnitude;
                            if (m < nearest)
                            {
                                nearest = m;
                                seat = seatCollisions[i].GetComponent<Seat>();
                            }
                        }
                    }
                    if (seat.isEmpty == false || seat.isTrap)
                    {
                        seat = null;
                        return;
                    }
                    Active = false;
                    EndAction();
                    if (seat != null)
                    {
                        seat.ShowHolder(true);
                        seat.SetAlpha(1);
                        seat.ShowName(true);
                        seat.CheckSeat(seat.Character);
                        ScreenPlay.ScreenPlayInstance.DoneSeatHideUI(seat.Character);
                        ConsumeMaterial();
                    }
                }
                else
                {
                    EndActionCurrent();
                }

            }
            
        }
    }
    private void ResetSeatCollision()
    {
        for (int i = 0; i < seatCollisions.Length; i++)
        {
            seatCollisions[i] = null;
        }
    }
    private void Update()
    {
        DoAction();
    }
}
