using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;

public class OrthographicCameraFitter : MonoBehaviour
{
    private int lastWidth = 1080, lastHeight = 2160;
    private float orthographicSizeDefault = 10.8f;
    // Start is called before the first frame update
    Camera camera;
    void Start()
    {
        //Fit();
        camera = GetComponent<Camera>();
    }
    private void Fit()
    {
        float targetAspect = 1f / 2f; // Tỷ lệ khung hình mong muốn (ví dụ: 9:16)
        float screenAspect = (float)Screen.width / Screen.height;

        if (screenAspect >= targetAspect) // màn hiện tại có chiều ngang dài hơn màn mong muốn
        {
            // Căn theo chiều cao
            camera.orthographicSize = orthographicSizeDefault; // Giá trị cố định theo thiết kế
        }
        else
        {
            // Căn theo chiều rộng
            camera.orthographicSize = orthographicSizeDefault / (screenAspect / targetAspect);
        }
    }
    private void Update()
    {
        if (Screen.width != lastWidth || Screen.height != lastHeight)
        {
            lastWidth = Screen.width;
            lastHeight = Screen.height;
            Fit();
        }
    }
}
