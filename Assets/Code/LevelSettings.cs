using System.Collections.Generic;
using UnityEngine;


namespace ScriptableObjectColor
{
    [CreateAssetMenu(menuName = "Create LevelSettings", fileName = "LevelSettings", order = 0)]
    public class LevelSettings : ScriptableObject
    {
        public List<RowData> LevelData;
        public int Columns;
    }

    [System.Serializable]
    public class RowData
    {
        public Color Color;
    }
}