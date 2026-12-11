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
    
    private Dictionary<int, int[]> _chart;

    private void OnEnable()
    {
        Store.startComposer += StartComposer;
        Store.validActiveBeatEvent += OnValidActiveBeatEvent;
    }

    private void OnDisable()
    {
        Store.startComposer -= StartComposer;
        Store.validActiveBeatEvent -= OnValidActiveBeatEvent;
    }

    private void StartComposer(Dictionary<int, int[]> chart)
    {
        _chart = chart;
    }

    private void OnValidActiveBeatEvent()
    {
        int activeBeat = store.GetActiveBeat();
        if (!_chart.ContainsKey(activeBeat))
        {
            // Debug.Log("Composer does not have beat #" + activeBeat);
            // Fake Extra Charting, remove immediately after playtesting
            int[][] randomCars = new int[4][] { new int[3] { 1, 0, 0 } , new int[3] {0, 1, 0}, new int[3] {0, 0, 1}, new int[3] {0, 0, 0}};
            // int[] playerKiller = new int[3] { 1, 1, 1 }; // Spawns wall of cars when charting ends
            store.SpawnNpcCars(randomCars[Random.Range(0, randomCars.Length)]); 
            return;
        }
        // Debug.Log("Activating beat #" + activeBeat);
        store.SpawnNpcCars(_chart[activeBeat]);
    }

    // private void ImportLevelData()
    // {
    //     JsonReader.LevelData levelData = jsonReader.ImportLevelData(jsonFile);
    //     store.InitalizeMusicComponents(levelData);
    //     _chart = levelData.chart;
    // }

    // What is the next button to press on which beat?
    // Creates the level (???)

    // Stop the level
    // Called when GameManager emits end level event (thru store)


}
