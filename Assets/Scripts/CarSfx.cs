using System;
using UnityEngine;

public class CarSfx : MonoBehaviour
{
    [Header("Dependencies")] public AudioSource sfxAs;

    private void OnEnable()
    {
        Store.successEvent += OnSuccessEvent;
        Store.startLevel += OnStartLevel;
    }

    private void OnDisable()
    {
        Store.successEvent -= OnSuccessEvent;
        Store.startLevel -= OnStartLevel;
    }

    private void OnStartLevel()
    {
        sfxAs.clip.LoadAudioData();
    }

    private void OnSuccessEvent()
    {
        // sfxAs.time = 0.2f;
        Debug.Log("SFX Play");
        sfxAs.PlayOneShot(sfxAs.clip);
    }
}