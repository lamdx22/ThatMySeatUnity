using System.Collections;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using TMPro;
using UnityEngine;

public class FPSCounter : MonoBehaviour
{
    public float Fps;
    public TextMeshProUGUI fpsText;
    StringBuilder fpsStringBuilder;
    private void Start()
    {
        fpsStringBuilder = new StringBuilder();
        InvokeRepeating("GetFPS", 0, 1f);
    }
    private void GetFPS()
    {
        if (fpsText)
        {
            fpsStringBuilder.Clear();
            Fps = (int)(1f / Time.unscaledDeltaTime);
            fpsStringBuilder.AppendFormat("{0} fps", Fps);
            fpsText.text = fpsStringBuilder.ToString();
        }
    }
}
