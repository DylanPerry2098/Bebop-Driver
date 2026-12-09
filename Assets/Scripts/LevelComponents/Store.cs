using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Central data and event store for rhythm game components.
/// Stores various events to be emitted when other class call Store functions.
/// </summary>
public class Store : MonoBehaviour
{
    // <------ EVENTS ------>

    public static event Action startLevel;
    public static event Action updateLevel;
    public static event Action endLevel;
    
        // SongManager
    public static event Action<int, int, float> startMetronome;
    public static event Action<Dictionary<int, int[]>> startComposer;

    public static event Action<TextAsset> LoadJsonEvent;
    
        // MusicPlayer
    public static event Action<AudioSource> startMusicPlayer;
    public static event Action musicEnded;

    // Metronome
    public static event Action<int> indicateQuarterNote;
    public static event Action validActiveBeatEvent;
    public static event Action invalidActiveBeatEvent;
    public static event Action<int> emitLastBeatEvent;
    
    // Input Handler
    public static event Action<int> slideInputEvent;

    public static event Action<int> changeLaneEvent;
    // Composer
    public static event Action<int[]> SpawnCars;
    
    // Judge
    public static event Action successEvent;
    public static event Action failEvent;
    
    // Other
    public static event Action pauseGame;
    public static event Action resumeGame;
    public static event Action<bool> CanChangeLane;
    
    
    // <------ VARIABLES ------>
    private int input = 0;
    private float songPosition;
    
    private int activeBeat;
    private int lastBeat;

    [HideInInspector] private bool _canChangeLane = false;

    // Composer data
    private string title;
    private string artist;
    private string path;
    private int bpm;
    private int duration;
    private float offset;
    private Dictionary<int, int[]> _chart;

    private AudioSource musicAs;
    private AudioClip songClip;
    
    // <------ EVENT EMITTER FUNCTIONS ------>
    
    // Song Manager
    public void StartLevel(AudioSource musicAs)
    {
        startComposer?.Invoke(_chart);
        startMusicPlayer?.Invoke(musicAs);
        startMetronome?.Invoke(bpm, duration, offset);
        
        startLevel?.Invoke();
    }

    public void LoadJsonFile(TextAsset jsonFile)
    {
        LoadJsonEvent?.Invoke(jsonFile);
    }
    
    public void InitMusicComponents(JsonReader.LevelData levelData)
    {
        title = levelData.title;
        artist = levelData.artist;
        path = levelData.path;
        bpm = levelData.bpm;
        duration = levelData.duration;
        offset = levelData.offset;
        _chart = levelData.chart; // Shallow copy might be dangerous
    }

    public void UpdateLevel()
    {
        updateLevel?.Invoke();
    }

    public void EndLevel()
    {
        endLevel?.Invoke();
    }
    // Composer

    public void SpawnNpcCars(int[] carArray)
    {
        SpawnCars?.Invoke(carArray);
    }
    
    // Music Player
    public void UpdateSongPosition(float songPosition)
    {
        this.songPosition = songPosition;
    }

    public float GetSongPosition()
    {
        return songPosition;
    }

    public void MusicEnded()
    {
        musicEnded?.Invoke();
    }
    
    // Metronome
    public void UpdateLastBeat(int lastBeat)
    {
        this.lastBeat = lastBeat;
    }

    public void ValidActiveBeat(int activeBeat)
    {
        this.activeBeat = activeBeat;
        Debug.Log(activeBeat);
        validActiveBeatEvent?.Invoke();
    }

    public void InvalidActiveBeat()
    {
        activeBeat = -1;
        invalidActiveBeatEvent?.Invoke();
    }

    public void IndicateQuarterNote(int quarterNote)
    {
        indicateQuarterNote?.Invoke(quarterNote);
    }

    public int GetActiveBeat()
    {
        return activeBeat;
    }

    // Input Handler
    public void SlideInput(int input)
    {
        this.input = input;
        slideInputEvent?.Invoke(input);
        changeLaneEvent?.Invoke(input);
    }
    
    // Judge
    public void EmitFail()
    {
        failEvent?.Invoke();
    }

    public void EmitSuccess()
    {
        successEvent?.Invoke();
    }
    
    // Other

    public void PauseGame()
    {
        pauseGame?.Invoke();
    }

    public void ResumeGame()
    {
        resumeGame?.Invoke();
    }
    
    public void SetCanChangeLane(bool canChangeLane)
    {
        _canChangeLane = canChangeLane;
        CanChangeLane?.Invoke(canChangeLane);
    }
}
