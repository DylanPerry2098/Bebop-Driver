using System;
using System.Collections.Generic;
using Unity.VisualScripting;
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
        Debug.Log("Current Beat:" + activeBeat);
        if (!_chart.ContainsKey(activeBeat))
        {
            // int[][] randomCars = new int[4][] { new int[3] { 1, 0, 0 } , new int[3] {0, 1, 0}, new int[3] {0, 0, 1}, new int[3] {0, 0, 0}};
            // store.SpawnNpcCars(randomCars[Random.Range(0, randomCars.Length)]); 
            // int[] playerKiller = new int[3] { 1, 1, 1 }; // Spawns wall of cars when charting ends
            // store.SpawnNpcCars(playerKiller);
            return;
        }
        // Debug.Log("Activating beat #" + activeBeat);
        store.SpawnNpcCars(_chart[activeBeat]);
    }
}
