using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(UITweener))]
public class TweenerRandomDelay : MonoBehaviour
{
    public float minValue = 0f;
    public float maxValue = 1f;

    UITweener tweener;

    private void OnEnable()
    {
        if (tweener == null)
        {
            tweener = GetComponent<UITweener>();
        }

        tweener.delay = Random.Range(minValue, maxValue);
    }
}
