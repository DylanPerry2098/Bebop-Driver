using System;
using UnityEngine;

/// <summary>
/// Coordinates all the rhythm components via the <see cref="Store"/> class, and handles their Start and Update functions. <br />
/// These components include but are not limited to: <see cref="InputHandler"/>, <see cref="Composer"/>, <see cref="Judge"/>,
/// <see cref="Metronome"/>, and <see cref="MusicPlayer"/>.
/// </summary>
public class SongManager : MonoBehaviour
{
    [Header("Dependencies")]
    public Store store;
    public AudioSource musicAs;
    [Header("Json")]
    public TextAsset jsonFile;

    [Header("Start Position")] public int beatStartPosition = -1;

    
    private void OnEnable()
    {
        Store.musicEnded += EndLevel;
        Store.pauseGame += OnPauseGame;
        Store.resumeGame += OnResumeGame;
    }

    private void OnDisable()
    {
        Store.musicEnded -= EndLevel;
        Store.pauseGame -= OnPauseGame;
        Store.resumeGame -= OnResumeGame;
    }
    
    private void Start()
    {
        // Emits event telling all components (thru store) that game is starting
        // Give track to music player (thru store)
        // Give bpm to metronome (thru store)
        // Give level data to composer (thru store)
        store.LoadJsonFile(jsonFile);
        store.StartLevel(musicAs);

        if (beatStartPosition > 0)
        {
            ChangeSongPos(beatStartPosition);
        }
    }

    private void Update()
    {
        // Update
        // Listen to judge events (fail/succeed thru store) to keep score
        // Wait for event from music player (thru store) to stop the level
        // Or also through a low enough score
        store.UpdateLevel();
    }

    /// <summary>
    /// Ends the level when the music finishes playing.
    /// </summary>
    private void EndLevel()
    {
        // Stop the level
        store.EndLevel();
        
        // Compute player's final score
        // Show it to the player through a pause screen
    }
    
    /// <summary>
    /// Debug function for changing where the song starts.
    /// </summary>
    /// <param name="beat"></param>
    public void ChangeSongPos(int beat)
    {
        store.EmitChangeSongPos(beat);
    }
    
    /// <summary>
    /// Pauses the game.
    /// </summary>
    private void OnPauseGame()
    {
        Time.timeScale = 0;
    }

    /// <summary>
    /// Resumes the game.
    /// </summary>
    private void OnResumeGame()
    {
        Time.timeScale = 1;
    }

    
    
}
