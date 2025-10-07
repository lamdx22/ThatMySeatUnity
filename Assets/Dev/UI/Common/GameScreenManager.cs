using Hiker.GUI;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public enum ScreenType
{
    ScreenLoading,
    ScreenLogin,
    ScreenHome,
    ScreenPlay,
}
public class GameScreenManager : MonoBehaviour
{
    public static Dictionary<ScreenType, ScreenBase> screenPools = new Dictionary<ScreenType, ScreenBase>();
    private static ScreenBase currentScreen;
    public static ScreenType CurrentScreenType;
    private static GameScreenManager instance;

    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        this.transform.DestroyChildTranform();
    }
    public static void OpenScreen(ScreenType screen)
    {
        if (currentScreen != null)
        {
            currentScreen.OnDeactive();
        }
        if (screenPools.ContainsKey(screen))
        {
            currentScreen = screenPools[screen];
            CurrentScreenType = screen;
            currentScreen.OnActive();
        }
        else
        {
            var r = Resources.Load<ScreenBase>($"UI/Screens/{screen}");
            var s = Instantiate(r, instance.transform);
            currentScreen = s;
            screenPools.Add(screen, s);
            s.OnActive();
            CurrentScreenType = screen;
        }
    }
    public static void CloseAll()
    {
        instance.transform.DestroyChildTranform();
    }
}
