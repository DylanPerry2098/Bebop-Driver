using System;
using UnityEngine;

// Counts the beats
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

    private enum QuarterNote
    {
      First = 1, Second = 2, Third = 3, Fourth = 4
    }
    private float quarterNoteDurationMs;
    private QuarterNote currentQuarterNote;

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
        
        quarterNoteDurationMs = beatDurationMs / 4f;
        currentQuarterNote = QuarterNote.Fourth;
    }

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
            currentQuarterNote = QuarterNote.Fourth;
            store.IndicateQuarterNote( (int) currentQuarterNote);
            
            activeBeat = lastBeat;
            store.ValidActiveBeat(activeBeat);
        }
        else
        {
            DetermineQuarterNote();   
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

    private void DetermineQuarterNote()
    {
        float secondQuarterPosition =  nextBeatPosition - (2 * quarterNoteDurationMs);
        float thirdQuarterPosition = nextBeatPosition - (1 * quarterNoteDurationMs);
        float fourthQuarterPosition =  nextBeatPosition;
        
        if (currentQuarterNote != QuarterNote.First && (songPosition < secondQuarterPosition))
        {
            currentQuarterNote = QuarterNote.First;
            store.IndicateQuarterNote( (int) currentQuarterNote);
        } 
        else if (currentQuarterNote != QuarterNote.Second && (songPosition < thirdQuarterPosition))
        {
            currentQuarterNote = QuarterNote.Second;
            store.IndicateQuarterNote( (int) currentQuarterNote);
        }
        else if (currentQuarterNote !=  QuarterNote.Third && songPosition < fourthQuarterPosition)
        {
            currentQuarterNote = QuarterNote.Third;
            store.IndicateQuarterNote( (int) currentQuarterNote);
        }
    }
    

    
}
