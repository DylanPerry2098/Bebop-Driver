using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

// Writes a document saying which buttons must be pressed at which time
public class Composer : MonoBehaviour
{
    public Store store;
    public JsonReader jsonReader;
    public TextAsset jsonFile;
    
    private Dictionary<String, int[]> chart;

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
        
    }

    private void ImportLevelData()
    {
        JsonReader.LevelData levelData = jsonReader.ImportLevelData(jsonFile);
        store.InitalizeMusicComponents(levelData);
        chart = levelData.chart;
    }

    // What is the next button to press on which beat?
    // Creates the level (???)

    // Stop the level
    // Called when GameManager emits end level event (thru store)


}
