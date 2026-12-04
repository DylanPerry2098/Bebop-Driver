using System;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
using Image = UnityEngine.UI.Image;

public class BeatIndicator : MonoBehaviour
{
    // private TMP_Text text;

    public Image endIndicator;
    public Image firstQuarter;
    public Image secondQuarter;
    public Image thirdQuarter;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _material = GetComponent<Renderer>().material;
    }

    private void OnEnable()
    {
        Store.indicateQuarterNote += OnIndicateQuarterNote;
        Store.validActiveBeatEvent += OnValidActiveBeat;
        Store.invalidActiveBeatEvent += OnInvalidActiveBeat;
    }

    private void OnDisable()
    {
        Store.validActiveBeatEvent -= OnValidActiveBeat;
        Store.invalidActiveBeatEvent -= OnInvalidActiveBeat;
    }
    void OnIndicateQuarterNote(int quarterNote)
    {
        if (quarterNote == 1)
        {
            firstQuarter.color = Color.yellow;
            secondQuarter.color = Color.gray;
            thirdQuarter.color = Color.gray;
        }
        else if (quarterNote == 2)
        {
            firstQuarter.color = Color.gray;
            secondQuarter.color = Color.yellow;
            thirdQuarter.color = Color.gray;
        }
        else if (quarterNote == 3)
        {
            firstQuarter.color = Color.gray;
            secondQuarter.color = Color.gray;
            thirdQuarter.color = Color.yellow;
        }
        else if (quarterNote == 4)
        {
            firstQuarter.color = Color.gray;
            secondQuarter.color = Color.gray;
            thirdQuarter.color = Color.gray;
        }
        
        
    }

    void OnValidActiveBeat()
    {
        endIndicator.color = Color.green;
    }

    void OnInvalidActiveBeat()
    {
        endIndicator.color = Color.gray;
    }
}
