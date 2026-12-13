using System;
using TMPro;
using UnityEngine;

public class StreakUi : MonoBehaviour
{
    [SerializeField] private TMP_Text currentStreakText;
    [SerializeField] private TMP_Text maxStreakText;
    
    private void OnEnable()
    {
        Store.startLevel += OnStartLevel;
        Store.SetStreak += OnSetStreak;
    }

    private void OnDisable()
    {
        Store.startLevel -= OnStartLevel;
        Store.SetStreak -= OnSetStreak;
    }

    private void OnStartLevel()
    {
        currentStreakText.text = "Current Streak: 0";
        maxStreakText.text = "Max Streak:      0";
    }

    private void OnSetStreak(int currentStreak, int maxStreak)
    {
        currentStreakText.text = "Current Streak: " + currentStreak;
        maxStreakText.text = "Max Streak:      " + maxStreak;
    }
}
