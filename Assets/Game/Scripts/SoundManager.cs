using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SoundName
{
    GameOver,
    ButtonCllick,
    Collect,
    Zombie_Dead,
    Zombie_Live,
    Fire,
    HitWall,
    GameComplete
}

public class SoundManager : MonoBehaviour
{
    [SerializeField] public AudioSource Sound;
    [SerializeField] public AudioClip GameOver;
    [SerializeField] private AudioClip ButtonClick;
    [SerializeField] AudioClip Collect_sound;
    [SerializeField] AudioClip Zombie_Dead;
    [SerializeField] AudioClip Zombie_Live;
    [SerializeField] AudioClip Fire;
    [SerializeField] AudioClip HitWall;
    [SerializeField] AudioClip GameComplete;

    public static SoundManager instance { get; set; }

    private void Awake()
    {
        instance = this;
    }


    public void Play_Btn_Click_Sound()   
    {
        PlaySound_(ButtonClick);
    }

    public void PlaySound_(AudioClip clip)
    {
        if (Sound != null)
                Sound.PlayOneShot(clip);
        
    }

    public void SoundPlay(SoundName soundName)
    {
        switch (soundName)
        {
            case SoundName.GameOver:
                PlaySound_(GameOver);
                break;
            case SoundName.Collect:
                PlaySound_(Collect_sound);
                break;
            case SoundName.ButtonCllick:
                PlaySound_(ButtonClick);
                break;
            case SoundName.Fire:
                PlaySound_(Fire);
                break;
            case SoundName.Zombie_Live:
                PlaySound_(Zombie_Live);
                break;
            case SoundName.Zombie_Dead:
                PlaySound_(Zombie_Dead);
                break;
            case SoundName.HitWall:
                PlaySound_(HitWall);
                break;
            case SoundName.GameComplete:
                PlaySound_(GameComplete);
                break;
        }
    }
}
