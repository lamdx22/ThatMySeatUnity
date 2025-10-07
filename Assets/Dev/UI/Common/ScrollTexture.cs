using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScrollTexture : MonoBehaviour
{
    public Image img;
    public Vector2 scrollSpeed = new Vector2(0.5f, 0.5f);

    private Vector2 offset = Vector2.zero;

    void Update()
    {
        offset += scrollSpeed * Time.deltaTime;
        if (img != null)
        {
            img.material.mainTextureOffset = offset;
        }
    }
}
