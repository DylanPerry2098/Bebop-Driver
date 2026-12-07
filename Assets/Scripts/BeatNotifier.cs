using TMPro;
using UnityEngine;

public class BeatNotifier : MonoBehaviour
{
    [SerializeField] private TMP_Text notifierText;
    
    private void OnEnable()
    {
        Store.successEvent += OnSuccessEvent;
        Store.failEvent += OnFailEvent;
    }

    private void OnDisable()
    {
        Store.successEvent -= OnSuccessEvent;
        Store.failEvent -= OnFailEvent;
    }
    private void OnSuccessEvent()
    {
        // Debug.Log("Good!");
        notifierText.text = "GOOD!";
        notifierText.color = Color.green;
    }

    private void OnFailEvent()
    {
        // Debug.Log("Bad!");
        notifierText.text = "BAD!";
        notifierText.color = Color.red;
    }
}
