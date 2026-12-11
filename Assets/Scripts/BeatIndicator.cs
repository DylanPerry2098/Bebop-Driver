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

    public Sprite lightOn;
    public Sprite lightOff;
    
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

    void OnValidActiveBeat()
    {
        endIndicatorLeft.sprite = lightOn;
        endIndicatorRight.sprite = lightOn;
    }

    void OnInvalidActiveBeat()
    {
        endIndicatorLeft.sprite = lightOff;
        endIndicatorRight.sprite = lightOff;
    }
}
