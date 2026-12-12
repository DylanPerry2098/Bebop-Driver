using System;
using UnityEngine;

public class CarSfx : MonoBehaviour
{
    [Header("Dependencies")] 
    public AudioSource sfxAs;

    [Header("Clips")] 
    public AudioClip hitSfx;
    public AudioClip offbeatSfx;
    
    private void OnEnable()
    {
        Store.startLevel += OnStartLevel;
        Store.successEvent += OnSuccessEvent;
        Store.failEvent += OnFailEvent;
        Store.CarCollision += OnCarCollision;
        Store.startLevel += OnStartLevel;
    }
    
    private void OnDisable()
    {
        Store.startLevel -= OnStartLevel;
        Store.successEvent -= OnSuccessEvent;
        Store.failEvent -= OnFailEvent;
        Store.CarCollision -= OnCarCollision;
        Store.startLevel -= OnStartLevel;
    }

    private void OnStartLevel()
    {
        hitSfx.LoadAudioData();
        offbeatSfx.LoadAudioData();
    }

    private void OnSuccessEvent()
    {
        // sfxAs.time = 0.2f;
    }
    
    private void OnFailEvent()
    {
        sfxAs.PlayOneShot(offbeatSfx);
    }
    
    private void OnCarCollision()
    {
        sfxAs.PlayOneShot(hitSfx);
    }
}