using System;
using Unity.VisualScripting;
using UnityEngine;

/// Determines if the player's input is valid given the active beat, and the ability to change to the desired lane.
/// Calls Store.EmitSuccess if all tests pass, and Store.EmitFail if not.
public class Judge : MonoBehaviour
{
    [Header("Dependencies")]
    public Store store;
    
    private int lastScoredBeat = -1;
    private bool _canChangeLane = false;
    private bool levelEnded;

    private void OnEnable()
    {
        Store.slideInputEvent += OnSlideInputEvent;
        Store.CanChangeLane += OnCanChangeLane;
        Store.startLevel += OnStartLevel;
        Store.endLevel += OnEndLevel;
    }

    private void OnSlideInputEvent(int input)
    {
        VerifyInput(input);
    }

    private void OnCanChangeLane(bool canChangeLane)
    {
        _canChangeLane = canChangeLane;
    }

    private void OnStartLevel()
    {
        levelEnded = false;
    }

    private void OnEndLevel()
    {
        levelEnded = true;
    }

    private void OnDisable()
    {
        Store.slideInputEvent -= OnSlideInputEvent;
        Store.CanChangeLane -= OnCanChangeLane;
        Store.startLevel -= OnStartLevel;
        Store.endLevel -= OnEndLevel;
    }
    
    private void VerifyInput(int input)
    {
        if (levelEnded)
            return;

        int activeBeat = store.GetActiveBeat();
        
        if (activeBeat == -1)
        {
            store.EmitFail();
            return;
        }
        // Debug.Log();
        if (!_canChangeLane)
            return;

        if (activeBeat == lastScoredBeat)
            return;
        
        lastScoredBeat = activeBeat;
        store.EmitSuccess();
    }

    // Waits for next input
    // Checks if the beat is active
    // If beat is not active -> fail
    // If beat is active -> succeed

    // IGNORE LOGIC DOWN BELOW

    // Asks composer (in store) for next input
    // One button, one beat position

    // Wait for event from player input (in store) // Emits two events: fail or succeed
    // Compare button press to required press
    // If no match -> fail
    // If match, ask metronome (in store) for active beat
    // If active beat is closed (-1) -> fail
    // If active beat is open but different from composer beat -> fail
    // If active beat window closes on the recorded beat -> fail
    // Final: Same button on same beat -->> succeed
    // Go back to ask composer (in store) for next input

    // Stop the level
    // Called when SongManager emits end level signal
    // Stops judging player input and beat

}
