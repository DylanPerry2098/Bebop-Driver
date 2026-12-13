using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Detects when the player has done an input.
/// </summary>
public class InputHandler : MonoBehaviour
{
    [Header("Dependencies")]
    public Store store;

    public int input = 0;

    private void OnEnable()
    {
        Store.updateLevel += OnUpdateLevel;
        Store.validActiveBeatEvent += OnValidBeatEvent;
    }

    private void OnDisable()
    {
        Store.updateLevel -= OnUpdateLevel;
        Store.validActiveBeatEvent -= OnValidBeatEvent;
    }
    
    private void OnUpdateLevel() 
    {
        GetInput();
    }

    /// <summary>
    /// Checks if the player is trying to move left or right.
    /// </summary>
    public void GetInput()
    {
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            store.SlideInput(-1);
            // input = -1;
        }
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            store.SlideInput(1);
            // input = 1;
        }
    }

    public void OnValidBeatEvent()
    {
        // if (input != 0)
        // {
        //     store.SlideInput(input);
        // }
        // input = 0;
    }
}
