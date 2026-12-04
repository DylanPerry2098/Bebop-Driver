using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    [Header("Dependencies")]
    public Store store;

    private void OnEnable()
    {
        Store.updateLevel += OnUpdateLevel;
    }

    private void OnDisable()
    {
        Store.updateLevel -= GetInput;
    }
    
    private void OnUpdateLevel() 
    {
        GetInput();
    }

    public void GetInput()
    {
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            store.SlideInput(-1);
        }
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            store.SlideInput(1);
        }
    }
}
