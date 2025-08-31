using System;
using System.Collections.Generic;
using ScriptableObjectColor;
using UnityEngine;

namespace Code
{
    public class LevelGenerator : MonoBehaviour
    {
        [SerializeField] private Transform _spawnPoint;
        [SerializeField] private Brick _brickPrefab;

        List<Brick> _bricks = new List<Brick>();

        public void GenerateLevel(LevelSettings levelSettings)
        {
            Vector3 boundsSize = _brickPrefab.BrickSize;
            for (int j = 0; j < levelSettings.LevelData.Count; j++)
            {
                float realSpawnPointX = _spawnPoint.position.x - levelSettings.Columns / 2f * boundsSize.x;
                float spawnPointY = _spawnPoint.position.y - boundsSize.y * j;
                Color color = levelSettings.LevelData[j].Color;

                for (int i = 0; i < levelSettings.Columns; i++)
                {
                    float spawnPointX = realSpawnPointX + i * boundsSize.x;
                    Vector3 spawnPoint = new(spawnPointX, spawnPointY, 0);
                    var instance = Instantiate(_brickPrefab, spawnPoint, Quaternion.identity);
                    instance.SetColor(color);
                    _bricks.Add(instance);
                }
            }
        }
    }
}