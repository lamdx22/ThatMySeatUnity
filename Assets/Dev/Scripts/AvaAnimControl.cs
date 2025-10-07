using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AvaAnimControl : MonoBehaviour
{
    [SerializeField] private Animation anim;
    private static string Idle = "AvaIdle";
    private static string Idle2 = "AvaIdle2";
    private static float timeIdle2 = 2;
    private void OnEnable()
    {
        anim.Play(Idle);
    }
    public void TriggerIdle2()
    {
        anim.Play(Idle2);
        Utils.DoAction(this, () =>
        {
            anim.Play(Idle);
        }, timeIdle2);
    }
    public void TriggerVictory()
    {
        anim.Play(Idle2);
    }
}
