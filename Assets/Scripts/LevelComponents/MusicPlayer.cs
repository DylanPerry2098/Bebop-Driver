using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Serialization;

/// <summary>
/// Plays the music for the level.
/// <br/> If the game is paused, then the music is also paused. If the music stops, the level ends starting from here.
/// <br/> Contains song position data for <see cref="Metronome"/>.
/// </summary>
public class MusicPlayer : MonoBehaviour
{
    // Variable for holding audio file with 
    [Header("Dependencies")]
    public Store store;
    public AudioSource musicAs;
    private bool hasEnded;
    private bool isPaused;

    private void OnEnable()
    {
        Store.startMusicPlayer += StartMusicPlayer;
        Store.updateLevel += OnUpdateLevel;
        Store.pauseGame += OnPauseGame;
        Store.resumeGame += OnResumeGame;
        Store.failEvent += OnFailEvent;
        Store.validActiveBeatEvent += OnActiveBeatEvent;

        Store.ChangeSongPos += OnChangeSongPos; //DEBUG
    }

    private void OnDisable()
    {
        Store.startMusicPlayer -= StartMusicPlayer;
        Store.updateLevel -= OnUpdateLevel;
        Store.pauseGame -= OnPauseGame;
        Store.resumeGame -= OnResumeGame;
        Store.failEvent -= OnFailEvent;
        Store.validActiveBeatEvent -= OnActiveBeatEvent;
        
        Store.ChangeSongPos -= OnChangeSongPos; //DEBUG
    }

    /// <summary>
    /// Initalizes the music player and starts playing the music.
    /// </summary>
    /// <param name="path"></param>
    private void StartMusicPlayer(string path)
    {
        //TODO: Make file path load audio clip as opposed to plugging it the audio souce inside inspector.
        hasEnded = false;
        isPaused = false;
        musicAs.Play();
       
    }

    /// <summary>
    /// Called when <see cref="SongManager"/> updates the game.
    /// </summary>
    private void OnUpdateLevel()
    {
        UpdateSongPosition();
    }

    /// <summary>
    /// Updates the position of the song in ms and sends that information to <see cref="Metronome"/> via <see cref="Store"/>.
    /// <br/>If the music stops playing, calls <see cref="EndMusic"/>.
    /// </summary>
    private void UpdateSongPosition()
    {
        if (musicAs == null)
            return;

        float songPosition = musicAs.time * 1000f;
        store.UpdateSongPosition(songPosition);

        // // Ends the level when the music stops playing
        if (!isPaused && !musicAs.isPlaying && !hasEnded)
        {
            EndMusic();
        }
    }
    
    public void EndSong()
    {
        if (hasEnded)
            return;

        if (musicAs == null)
        {
            Debug.LogError("Cannot end the song before music has started.", this);
            return;
        }

        musicAs.Stop();
        EndMusic();
    }

    // Stop the music
    // Called when GameManager emits end level event (thru store)
    /// <summary>
    /// Lets <see cref="SongManager"/> know that the music has stopped through <see cref="Store.MusicEnded"/>
    /// </summary>
    private void EndMusic()
    {
        if (hasEnded)
            return;

        hasEnded = true;
        Debug.Log("Level has ended");
        store.MusicEnded();
    }

    /// <summary>
    /// Stops the music when the game is paused.
    /// </summary>
    private void OnPauseGame()
    {
        if (musicAs == null)
            return;

        isPaused = true;
        musicAs.Pause();
    }

    /// <summary>
    /// Resumes the music after the game is unpaused.
    /// </summary>
    private void OnResumeGame()
    {
        if (musicAs == null)
            return;

        isPaused = false;
        musicAs.UnPause();
    }

    /// <summary>
    /// Makes the music inaudible when the player moves off-beat.
    /// </summary>
    private void OnFailEvent()
    {
        musicAs.volume = 0.0f;
    }

    /// <summary>
    /// Resets the music's volume back to normal on the on-beat after the player's off-beat mistake.
    /// </summary>
    private void OnActiveBeatEvent()
    {
        musicAs.volume = 1f;
    }

    /// <summary>
    /// Changes the position of the song for charting purposes.
    /// </summary>
    /// <param name="beat"></param>
    private void OnChangeSongPos(int beat, int bpm)
    {
        float newSongTime = (60f / bpm) * beat;
        musicAs.time = newSongTime;
    }
}
