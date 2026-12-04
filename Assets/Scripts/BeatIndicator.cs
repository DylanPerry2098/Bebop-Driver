using UnityEngine;

public class BeatIndicator : MonoBehaviour
{
    private Material _material;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _material = GetComponent<Renderer>().material;
    }

    private void OnEnable()
    {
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
        _material.color = Color.green;
    }

    void OnInvalidActiveBeat()
    {
        _material.color = Color.white;
    }
}
