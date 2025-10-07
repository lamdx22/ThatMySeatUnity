using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UserInfoUtils;

public class CacheGameData : MonoBehaviour
{
    public static CacheGameData Instance;
    public TreasureClimbData treasureClimb;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
    }

    public void CacheTreasureClimbData(TreasureClimbData data)
    {
        treasureClimb = new TreasureClimbData() 
        {
            Level = data.Level,
            JoinTime = data.JoinTime,
            PlayerCount = data.PlayerCount
        };
    }
}
