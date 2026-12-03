using System;
using System.Collections.Generic;
using UnityEngine;

public class JsonReader: MonoBehaviour
{
    [System.Serializable]
    public class LevelData
    {
        public String title;
        public String artist;
        public String path;
        public int bpm;
        public int duration;
        public float offset;
        public Dictionary<String, int[]> chart;
    }
    
    public LevelData ImportLevelData(TextAsset jsonText)
    {
        LevelData levelData = new LevelData();
        levelData = JsonUtility.FromJson<LevelData>(jsonText.text);
        return levelData;
    }
}
