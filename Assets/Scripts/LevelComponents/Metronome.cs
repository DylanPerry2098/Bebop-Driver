using System;
using UnityEngine;

/// <summary>
/// Calculates the beats of the song from the current song position data in milliseconds.
/// </summary>
public class Metronome : MonoBehaviour
{
    [Header("Dependencies")]
    public Store store;
    // Events
    // Central to Conducting.
    private float bpm; // Beats per minute of song
    private float beatDurationMs; // Time duration of beat, calculated from BPM
    private float offset; // Offsets mp3 metadata to play on time. Positive values must me minused
    private float songPosition; // Keeps EVERYTHING in sync // Set from corresponding variable on Audio Object

    private float songDurationMs;
    
    private int lastBeat = 0;
    private float nextBeatPosition;
    private int activeBeat = -1; // The current beat. Value is current beat if valid, -1 if otherwise
    
    private float margin = 300f; // Margin of error in milliseconds
    
    private float activeBeatStartPos;
    private float activeBeatEndPos;

    private void OnEnable()
    {
        Store.startMetronome += StartMetronome;
        Store.updateLevel += UpdateMetronome;
    }

    private void OnDisable()
    {
        Store.startMetronome -= StartMetronome;
        Store.updateLevel -= UpdateMetronome;
    }

    /// <summary>
    /// Initalizes the bpm, the next beat position, and the active beat start and end position.
    /// </summary>
    /// <param name="bpm">The beats per minute of the song</param>
    /// <param name="duration">How long the song lasts (not used)</param>
    /// <param name="offset">The mp3 offset in ms</param>
    private void StartMetronome(int bpm, int duration, float offset)
    {
        this.bpm = bpm;
        songDurationMs = duration * 1000f;
        this.offset = offset;
        
        beatDurationMs = (60f / bpm) * 1000f;
        nextBeatPosition = beatDurationMs;
        
        activeBeat = -1;
        activeBeatStartPos = nextBeatPosition - margin;
        activeBeatEndPos = nextBeatPosition + margin;
    }

    /// <summary>
    /// Gets the current song position in ms, determines if the song position has arrived at the next beat, and if the song is currently in the active beat or otherwise.
    /// <br/><br/>Emits events for whether the song is currently in the active beat or the invalid beat (off-beat).
    /// </summary>
    private void UpdateMetronome()
    {
        songPosition = store.GetSongPosition() + offset;
        
        if (songPosition >= nextBeatPosition)
        {
            lastBeat += 1;
            store.UpdateLastBeat(lastBeat);
            
            nextBeatPosition += beatDurationMs;
            activeBeatStartPos = nextBeatPosition - margin;
            activeBeatEndPos = nextBeatPosition + margin;
        }
        
        if (songPosition > activeBeatStartPos && songPosition < activeBeatEndPos)
        {
            if (activeBeat != -1)
            {
                return;
            }
            activeBeat = lastBeat;
            store.ValidActiveBeat(activeBeat);
        }
        else
        {
            // set active beat to invalid
            if (activeBeat == -1)
            {
                return;
            }
            
            activeBeat = -1;
            store.InvalidActiveBeat();
        }
        // Debug.Log(activeBeat);
    }
    

    
}
