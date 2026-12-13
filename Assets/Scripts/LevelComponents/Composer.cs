using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

/// <summary>
/// Fills the level with cars according to the level chart.
/// </summary>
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

    /// <summary>
    /// Initalizes <see cref="_chart"/> to the imported chart.
    /// </summary>
    /// <param name="chart"></param>
    private void StartComposer(Dictionary<int, int[]> chart)
    {
        _chart = chart;
    }

    /// <summary>
    /// Spawns cars on the road every beat if there are cars to be placed.
    /// </summary>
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
