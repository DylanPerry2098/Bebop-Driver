using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Deserializes a provided JSON file containing level metadata, metronome settings, and the level's chart.
/// </summary>
public class JsonReader: MonoBehaviour
{
    [Header("Dependencies")] 
    public Store store;
    
    [System.Serializable]
    public class KeyValuePair
    {
        public int key;
        public int[] value;
    }
    
    /// <summary>
    /// The metadata for the song and the level chart.
    /// </summary>
    [System.Serializable]
    public struct LevelData
    {
        public String title;
        public String artist;
        public String path;
        public int bpm;
        public int duration;
        public float offset;
        public List<KeyValuePair> chartList;
        [NonSerialized, HideInInspector] public Dictionary<int, int[]> chart;

        /// <summary>
        /// Converts the deserialized <see cref="chartList"/> into a <see cref="Dictionary{TKey,TValue}"/> called <see cref="chart"/>.
        /// </summary>
        public void initalizeChart()
        {
            chart = new Dictionary<int, int[]>();
            foreach (KeyValuePair chartItem in chartList)
            {
                chart[chartItem.key] = chartItem.value;
            }
        }
    }

    private void OnEnable()
    {
        Store.LoadJsonEvent += ImportLevelData;
    }

    private void OnDisable()
    {
        Store.LoadJsonEvent -= ImportLevelData;
    }

    /// <summary>
    /// Imports and initalizes the level data though the <see cref="LevelData"/> struct.
    /// </summary>
    /// <param name="jsonText">The JSON file containing the level data</param>
    private void ImportLevelData(TextAsset jsonText)
    {
        LevelData levelData = new LevelData();
        levelData = JsonUtility.FromJson<LevelData>(jsonText.text);
        levelData.initalizeChart();
        
        store.InitMusicComponents(levelData);
    }
}
