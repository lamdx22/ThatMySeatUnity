using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager UIManagerInstance;
    public Camera UICamera;
    public Transform UILayerTop;
    private void Awake()
    {
        UIManagerInstance = this;
        DontDestroyOnLoad(this);
    }
    public Vector2 GetWorldPosition()
    {
#if UNITY_EDITOR
        return UICamera.ScreenToWorldPoint(Input.mousePosition);
#else
        return UICamera.ScreenToWorldPoint(Input.GetTouch(0).position);
#endif
    }
}
