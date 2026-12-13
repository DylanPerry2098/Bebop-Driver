using System;
using UnityEngine;

public class Streak : MonoBehaviour
{
    [Header("Dependencies")] 
    public Store store;

    private int currentStreak = 0;
    private int maxStreak = 0;
    
    private void OnEnable()
    {
        Store.successEvent += IncrementStreak;
        Store.failEvent += ResetStreak;
        Store.CarCollision += ResetStreak;
    }

    private void OnDisable()
    {
        Store.successEvent += IncrementStreak;
        Store.failEvent += ResetStreak;
        Store.CarCollision += ResetStreak;
    }
    
    public void IncrementStreak()
    {
        currentStreak += 1;
        maxStreak = (maxStreak < currentStreak) ? currentStreak : maxStreak;
        store.EmitSetStreak(currentStreak, maxStreak);
    }

    public void ResetStreak()
    {
        currentStreak = 0;
        store.EmitSetStreak(currentStreak, maxStreak);
    }
    
    
}
