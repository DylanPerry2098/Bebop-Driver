using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Serialization;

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

    private void StartMusicPlayer(string path)
    {
        //TODO: Make file path load audio clip as opposed to plugging it the audio souce inside inspector.
        hasEnded = false;
        isPaused = false;
        musicAs.Play();
       
    }

    private void OnUpdateLevel()
    {
        UpdateSongPosition();
    }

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
    private void EndMusic()
    {
        if (hasEnded)
            return;

        hasEnded = true;
        Debug.Log("Level has ended");
        store.MusicEnded();
    }

    private void OnPauseGame()
    {
        if (musicAs == null)
            return;

        isPaused = true;
        musicAs.Pause();
    }

    private void OnResumeGame()
    {
        if (musicAs == null)
            return;

        isPaused = false;
        musicAs.UnPause();
    }

    private void OnFailEvent()
    {
        musicAs.volume = 0.0f;
    }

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
