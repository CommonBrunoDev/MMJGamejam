using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SoundManager : Singleton<SoundManager>
{
    public float globalVolumeMod = 1;
    public float musicVolumeMod = 1;
    public float sfxVolumeMod = 1;
    public float stepVolumeMod = 1;
    private float pauseMod = 0.5f;
    
    [SerializeField] private float fadeSpeed = 0.1f;
    
    private AudioSource _source;
    private AudioClip currentMusic;
    private float fadeVolume = 0;

    public PlayerInput input;
    public AudioClip test1;
    public AudioClip test2;

    void  Start()
    {
        _source = GetComponent<AudioSource>();
        _source.loop = true;
    }
    
    private void Update()
    {
        //Test
        if (input.actions["PrimaryAction"].WasPressedThisFrame())
        {
            StopAllCoroutines();
            Debug.Log("Primary Pressed");
            StartCoroutine(FadeIntoNew(test1));
        }

        if (input.actions["SecondaryAction"].WasPressedThisFrame())
        {
            StopAllCoroutines();
            Debug.Log("Secondary Pressed");
            StartCoroutine(FadeIntoNew(test2));
        }
    }

    IEnumerator FadeIntoNew(AudioClip newMusic = null)
    {
        //Doesnt do anything if the same music attempts to play
        if (currentMusic == newMusic && fadeVolume >= 0.99f)
            yield break;
        
        //Checks if there is a need to fade out the current song
        if (fadeVolume > 0 && currentMusic != null && currentMusic != newMusic)
        {
            for (; fadeVolume > 0; fadeVolume -= fadeSpeed)
            {
                SetMusicVolume();
                yield return new WaitForSeconds(.1f);
            }
            SetMusicVolume(0);
            yield return new WaitForSeconds(.2f);
        }

        if (currentMusic != newMusic)
        {
            currentMusic = newMusic;
            _source.generator = newMusic;
            _source.Play();
        }
            
        //Ends in silence if no added song
        if (newMusic != null)
        {
            for (; fadeVolume < 1; fadeVolume += fadeSpeed)
            {
                SetMusicVolume();
                yield return new WaitForSeconds(.1f);
            }
            
            SetMusicVolume(1);
        }
    }

    private void SetMusicVolume(float v = -1f)
    {
        if (v >= 0)
        { fadeVolume = v; }
        _source.volume = fadeVolume *  globalVolumeMod *  musicVolumeMod * (GameManager.Instance.IsGamePaused ? pauseMod : 1);
    }

    public void PauseMusic()
    {
        _source.pitch = GameManager.Instance.IsGamePaused ? 0.6f : 1;
        SetMusicVolume();
    }
}
