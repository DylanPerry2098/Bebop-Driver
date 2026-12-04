using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UIElements;
using Image = UnityEngine.UI.Image;

public class BeatIndicator : MonoBehaviour
{
    // private TMP_Text text;

    public Image endIndicatorLeft;
    public Image endIndicatorRight;
    
    private void OnEnable()
    {
        // Store.indicateQuarterNote += OnIndicateQuarterNote;
        Store.validActiveBeatEvent += OnValidActiveBeat;
        Store.invalidActiveBeatEvent += OnInvalidActiveBeat;
    }

    private void OnDisable()
    {
        Store.validActiveBeatEvent -= OnValidActiveBeat;
        Store.invalidActiveBeatEvent -= OnInvalidActiveBeat;
    }
    // void OnIndicateQuarterNote(int quarterNote)
    // {
    //     if (quarterNote == 2)
    //     {
    //         secondQuarterLeft.color = Color.yellow;
    //         secondQuarterRight.color = Color.yellow;
    //     }
    //     else
    //     {
    //         secondQuarterLeft.color = Color.gray;
    //         secondQuarterRight.color = Color.gray;
    //     }
    //     
    // }

    void OnValidActiveBeat()
    {
        endIndicatorLeft.color = Color.green;
        endIndicatorRight.color = Color.green;
    }

    void OnInvalidActiveBeat()
    {
        endIndicatorLeft.color = Color.gray;
        endIndicatorRight.color = Color.gray;
    }
}
