using System;
using System.Collections;
using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    // Variable for holding audio file with 
    [Header("Dependencies")]
    public Store store;
    private AudioSource _musicAs;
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

    private void StartMusicPlayer(AudioSource music)
    {
        _musicAs = music;
        hasEnded = false;
        isPaused = false;
        _musicAs.Play();
       
    }

    private void OnUpdateLevel()
    {
        UpdateSongPosition();
    }

    private void UpdateSongPosition()
    {
        if (_musicAs == null)
            return;

        float songPosition = _musicAs.time * 1000f;
        store.UpdateSongPosition(songPosition);

        // // Ends the level when the music stops playing
        if (!isPaused && !_musicAs.isPlaying && !hasEnded)
        {
            EndMusic();
        }
    }

    public void EndSong()
    {
        if (hasEnded)
            return;

        if (_musicAs == null)
        {
            Debug.LogError("Cannot end the song before music has started.", this);
            return;
        }

        _musicAs.Stop();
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
        if (_musicAs == null)
            return;

        isPaused = true;
        _musicAs.Pause();
    }

    private void OnResumeGame()
    {
        if (_musicAs == null)
            return;

        isPaused = false;
        _musicAs.UnPause();
    }

    private void OnFailEvent()
    {
        _musicAs.volume = 0.0f;
    }

    private void OnActiveBeatEvent()
    {
        _musicAs.volume = 1f;
    }

    /// <summary>
    /// Changes the position of the song for charting purposes.
    /// </summary>
    /// <param name="beat"></param>
    private void OnChangeSongPos(int beat, int bpm)
    {
        float newSongTime = (60f / bpm) * beat;
        _musicAs.time = newSongTime;
    }
}
