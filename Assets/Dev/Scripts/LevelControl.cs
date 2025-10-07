using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using LitJson;
using UnityEngine;
using static ScreenPlay;
public class LevelControl : MonoBehaviour
{
    public static LevelControl LevelControlInstance;
    [HideInInspector] public string ClueJSON;
    private ClueConfig clueConfig;
    public ClueConfig ClueConfig => clueConfig;
    private Dictionary<string, Seat> seatDics = new Dictionary<string, Seat>();
    private List<Seat> seats = new List<Seat>();
    public Dictionary<string, Seat> SeatDics => seatDics;
    private void Awake()
    {
        LevelControlInstance = this;
    }
    public void OnStart()
    {
        LoadCluesConfig();
        GetSeats();
        ScreenPlayInstance?.SetZoomDef();
        Utils.DoActionDelayFrame(this, () =>
        {
            LevelAreaSafe.GetBoundBegin?.Invoke();
        }, 2);
        GameControl.GameControlInstance.ShowBlackPanel(false);
    }
    private void LoadCluesConfig()
    {
        //Localization.Get($"Clue_L{GameClient.Instance.UInfo.Progress.CurLevel + 1}");
        clueConfig = JsonMapper.ToObject<ClueConfig>(ClueJSON);
        ScreenPlayInstance?.LoadClues(clueConfig);
    }
    public void GetSeats()
    {
        seatDics.Clear();
        Seat[] seats = this.gameObject.GetComponentsInChildren<Seat>();
        for (int i = 0; i < seats.Length; i++)
        {
            if (seatDics.ContainsKey(seats[i].Character) == false)
            {
                seatDics.Add(seats[i].Character, seats[i]);
            }
        }
    }
    public void TweenCharacterClue(string name)
    {
        if (seatDics.ContainsKey(name))
        {
            seatDics[name].TweenCharacter();
        }
    }
    public Seat GetSeat(string character)
    {
        if (seatDics.ContainsKey(character))
        {
            return seatDics[character];
        }
        return null;
    }
    float intervalTriggerRelax = 5;
    float tick;
    private void Update()
    {
        tick += Time.deltaTime;
        if (tick >= intervalTriggerRelax)
        {
            tick = 0;
            this.seats.Clear();
            foreach (var s in seatDics)
            {
                if (s.Value.isEmpty == false)
                {
                    this.seats.Add(s.Value);
                }
            }
            int l = this.seats.Count;
            if (l > 0)
            {
                int i = UnityEngine.Random.Range(0, l);
                this.seats[i].TriggerAnimRelax();
            }
        }
    }
}
