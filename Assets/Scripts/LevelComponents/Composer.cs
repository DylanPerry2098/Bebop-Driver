using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.TerrainTools;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

// Writes a document saying which buttons must be pressed at which time
public class Composer : MonoBehaviour
{
    [Header("Dependencies")]
    public Store store;
    [Header("Json")]
    public JsonReader jsonReader;
    public TextAsset jsonFile;
    
    private Dictionary<int, int[]> _chart;

    private void Awake()
    {
        Store.startComposer += StartComposer;
        Store.validActiveBeatEvent += OnValidActiveBeatEvent;
    }

    private void StartComposer()
    {
        // Get Title, BPM, song length, offset
        ImportLevelData();
    }

    private void OnValidActiveBeatEvent()
    {
        int activeBeat = store.GetActiveBeat();
        if (!_chart.ContainsKey(activeBeat))
        {
            // Debug.Log("Composer does not have beat #" + activeBeat);
            // store.SpawnNpcCars(new int[3] {UnityEngine.Random.Range(-1, 2), UnityEngine.Random.Range(-1, 2), UnityEngine.Random.Range(-1, 2)}); // Fake Extra Charting, remove immediately after playtesting
            return;
        }
        // Debug.Log("Activating beat #" + activeBeat);
        store.SpawnNpcCars(_chart[activeBeat]);
    }

    private void ImportLevelData()
    {
        JsonReader.LevelData levelData = jsonReader.ImportLevelData(jsonFile);
        store.InitalizeMusicComponents(levelData);
        _chart = levelData.chart;
    }

    // What is the next button to press on which beat?
    // Creates the level (???)

    // Stop the level
    // Called when GameManager emits end level event (thru store)


}
