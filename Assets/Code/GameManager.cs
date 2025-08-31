using ScriptableObjectColor;
using UnityEngine;

namespace Code
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private LevelGenerator _levelGenerator;
        [SerializeField] private LevelSettings _levelSettings;
        private void Start()
        {
            _levelGenerator.GenerateLevel(_levelSettings);
        }
    }
}