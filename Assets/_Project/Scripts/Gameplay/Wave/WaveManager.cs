using UnityEngine;
using System;

namespace _Project.Scripts.Gameplay.Wave
{
    public class WaveManager : MonoBehaviour
    {
        [SerializeField] private GameObject enemyPrefab;
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField] private int[] enemiesPerWave = { 3, 4, 1 };

        public event Action FloorClear;
        private GameObject[] _spawnedEnemies;
        private int _currentWaveIndex;

        private void Start()
        {
            if (!HasValidSetup())
            {
                enabled = false;
                return;
            }

            SpawnWave();
        }

        private void Update()
        {
            if (!AreAllEnemiesDefeatd())
            {
                return;
            }

            _currentWaveIndex++;
            if (_currentWaveIndex >= enemiesPerWave.Length)
            {
                Debug.Log("Floor Clear!");
                FloorClear?.Invoke();
                enabled = false;
                return;
            }

            SpawnWave();
        }

        private bool HasValidSetup()
        {
            if (enemyPrefab == null || spawnPoints == null || spawnPoints.Length == 0 || enemiesPerWave == null ||
                enemiesPerWave.Length == 0)
            {
                Debug.LogError(
                    "WaveManager cần Enemy Prefab, Spawn Points và ít nhất một Wave.",
                    this
                );
                return false;
            }

            foreach (Transform spawnPoint in spawnPoints)
            {
                if (spawnPoint == null)
                {
                    Debug.LogError("Một Spawn Point chưa được gán.", this);
                    return false;
                }
            }

            foreach (int enemyCount in enemiesPerWave)
            {
                if (enemyCount <= 0)
                {
                    Debug.LogError("Số Enemy trong mỗi Wave phải lớn hơn 0.", this);
                    return false;
                }
            }

            return true;
        }

        private void SpawnWave()
        {
            int enemyCount = enemiesPerWave[_currentWaveIndex];
            _spawnedEnemies = new GameObject[enemyCount];
            Debug.Log($"Bắt đầu Wave {_currentWaveIndex + 1}");

            for (int i = 0; i < enemyCount; i++)
            {
                Transform spawnPoint = spawnPoints[i % spawnPoints.Length];
                _spawnedEnemies[i] = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
            }
        }

        private bool AreAllEnemiesDefeatd()
        {
            foreach (GameObject enemy in _spawnedEnemies)
            {
                if (enemy != null)
                {
                    return false;
                }
            }

            return true;
        }
    }
}