using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioSourceLifeTime : MonoBehaviour
{
    public bool Playing;
    private float lifeTime;
    [SerializeField] private AudioSource audioSource;
    private void SetLifeTime(float lifeTime)
    {
        this.lifeTime = lifeTime;
        Playing = true;
        Invoke("Deactive", lifeTime);
    }
    private void Deactive()
    {
        Playing = false;
    }
    public void Play(AudioClip clip)
    {
        audioSource.clip = clip;
        audioSource.Play();
        SetLifeTime(1);
    }
}
