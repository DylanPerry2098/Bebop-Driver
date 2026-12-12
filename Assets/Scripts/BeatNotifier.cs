using System.Collections;
using TMPro;
using UnityEngine;

public class BeatNotifier : MonoBehaviour
{
    [SerializeField] private TMP_Text notifierText;

    private string goodText = "GOOD!";
    private string badText = "BAD!";
    
    private void OnEnable()
    {
        Store.startLevel += OnStartLevel;
        Store.successEvent += OnSuccessEvent;
        Store.failEvent += OnFailEvent;
        Store.validActiveBeatEvent += OnValidBeatEvent;
        Store.invalidActiveBeatEvent += OnInvalidBeatEvent;
        Store.endLevel += OnEndLevel;
    }

    private void OnDisable()
    {
        Store.startLevel -= OnStartLevel;
        Store.successEvent -= OnSuccessEvent;
        Store.failEvent -= OnFailEvent;
        Store.validActiveBeatEvent -= OnValidBeatEvent;
        Store.invalidActiveBeatEvent -= OnInvalidBeatEvent;
        Store.endLevel -= OnEndLevel;
    }

    private void OnStartLevel()
    {
        notifierText.text = "";
    }

    private void OnEndLevel()
    {
        notifierText.text = "";
    }
    
    private void OnSuccessEvent()
    {
        // Debug.Log("Good!");
        notifierText.text = goodText;
        notifierText.color = Color.green;
    }

    private void OnFailEvent()
    {
        // Debug.Log("Bad!");
        notifierText.text = badText;
        notifierText.color = Color.red;
    }

    private void OnValidBeatEvent()
    {
        if (!notifierText.text.Equals(goodText))
        {
            return;
        }
        notifierText.text = "";
    }

    private void OnInvalidBeatEvent()
    {
        if (!notifierText.text.Equals(badText))
        {
            return;
        }

        notifierText.text = "";
    }
}
