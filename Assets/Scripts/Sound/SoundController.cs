using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Unity.Scripting.LifecycleManagement;

public enum SoundType
{
    FOOTSTEP,
    JUMP,
    LANDING,
}

[RequireComponent(typeof(AudioSource)), ExecuteInEditMode]
[AutoStaticsCleanup]
public partial class SoundController : MonoBehaviour
{
    [SerializeField] private SoundList[] _soundList;
    private static SoundController _instance;
    private AudioSource _audioSource;

    private void Awake()
    {
        _instance = this;
    }

    private void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    public static void PlaySound(SoundType soundType, float volume = 1f)
    {
        AudioClip[] sounds = _instance._soundList[(int)soundType].sounds;
        AudioClip randomSound = sounds[UnityEngine.Random.Range(0, sounds.Length)];
        _instance._audioSource.PlayOneShot(randomSound, volume);
    }

#if UNITY_EDITOR
    private void OnEnable()
    {
        string[] soundNames = Enum.GetNames(typeof(SoundType));
        Array.Resize(ref _soundList, soundNames.Length);
        for (int i=0; i< soundNames.Length; i++)
        {
            _soundList[i].name = soundNames[i];
        }
    }
#endif
}

[Serializable]
public struct SoundList
{
    public AudioClip[] sounds {get => _sounds;}
    [HideInInspector] public string name;
    [SerializeField] private AudioClip[] _sounds;
}