using System;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// Determines if the player's input is valid given the active beat, and the ability to change to the desired lane.
/// <br/><br/> Calls <see cref="Store.EmitSuccess"/> if all tests pass, and <see cref="Store.EmitFail"/> if not.
/// </summary>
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

    /// <summary>
    /// Recieves the player's input to be validated.
    /// </summary>
    /// <param name="input">The player's input. Negative for left and positive for right.</param>
    private void OnSlideInputEvent(int input)
    {
        VerifyInput(input);
    }

    /// <summary>
    /// Updates the car's ability to change lanes in relation to the input. The event chain happens during <see cref="VerifyInput"/>
    /// </summary>
    /// <param name="canChangeLane">A bool for if the player can change lanes with the given input.</param>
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
    
    /// <summary>
    /// Determines if the player's input has occurred on or off the active beat and emits events for both scenarios.
    /// </summary>
    /// <param name="input">The player's input. Negative for left and positive for right.</param>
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

}
