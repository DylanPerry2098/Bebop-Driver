using System;
using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    // Variable for holding audio file with 
    public Store store;
    private AudioSource _music;
    private bool hasEnded;

    private void OnEnable()
    {
        Store.startMusicPlayer += StartMusicPlayer;
        Store.updateLevel += OnUpdateLevel;
        
        Store.pauseGame += OnPauseGame;
        Store.resumeGame += OnResumeGame;
    }

    private void OnDisable()
    {
        Store.startMusicPlayer -= StartMusicPlayer;
        Store.updateLevel -= UpdateSongPosition;
    }

    private void StartMusicPlayer(AudioSource music)
    {
        _music = music;
        hasEnded = false;
        _music.Play();
       
    }

    private void OnUpdateLevel()
    {
        UpdateSongPosition();
    }

    private void UpdateSongPosition()
    {
        float songPosition = _music.time * 1000f;
        store.UpdateSongPosition(songPosition);

        // // Ends the level when the music stops playing
        // if (!_music.isPlaying && !hasEnded)
        // {
        //     EndMusic();
        // }
        EndSong();
    }

    public void EndSong()
    {
        if (hasEnded)
            return;

        if (_music == null)
        {
            Debug.LogError("Cannot end the song before music has started.", this);
            return;
        }

        _music.Stop();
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
        _music.Pause();
    }

    private void OnResumeGame()
    {
        _music.Play();
    }
    
}
