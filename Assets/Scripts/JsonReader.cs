using System;
using System.Collections.Generic;
using UnityEngine;

public class JsonReader: MonoBehaviour
{
    [System.Serializable]
    public class KeyValuePair
    {
        public int key;
        public int[] value;
    }
    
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
        [HideInInspector] public Dictionary<int, int[]> chart;
    }
    
    public LevelData ImportLevelData(TextAsset jsonText)
    {
        LevelData levelData = new LevelData();
        levelData = JsonUtility.FromJson<LevelData>(jsonText.text);
        levelData.chart = new Dictionary<int, int[]>();
        
        foreach (KeyValuePair chartItem in levelData.chartList)
        {
            levelData.chart[chartItem.key] = chartItem.value;
        }
        return levelData;
    }
}
