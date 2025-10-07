using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AudioClipSelector", menuName = "ScriptObject/AudioClipSelector", order = 3)]
public class AudioClipSelector : ScriptableObject
{
    [SerializeField] private List<AudioClip> audioClips;
    public AudioClip GetAudioClipByName(string name)
    {
        return audioClips.Find(x => x.name == name);
    }
}
