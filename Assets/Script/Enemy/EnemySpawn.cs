using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    [SerializeField]
    private Transform[] _spawnPoints;
    [SerializeField]
    private GameObject[] _spawnEnemyPrefabs;
    [SerializeField]
    private float _spawnOffset = 1f;
    [SerializeField]
    private int _spawnCount = 1;
    [SerializeField]
    private Transform GroupEnemy;

    void Start()
    {
        StartCoroutine(SpawnCoroutine());
    }

    private IEnumerator SpawnCoroutine()
    {
        while(true)
        {
            if (_spawnCount > 5)
            {
                _spawnCount = 5;
            }
            for (int i = 0; i < _spawnCount; i++)
            {
                SpawnEnemy();
            }
            yield return new WaitForSeconds(_spawnOffset);
        }
    }

    private void SpawnEnemy()
    {
        int randomSpawnPositionNumber = Random.Range(0, _spawnPoints.Length);
        int randomSpawnEnemyType = Random.Range(0, _spawnEnemyPrefabs.Length);
        GameObject instans = Instantiate(_spawnEnemyPrefabs[randomSpawnEnemyType], _spawnPoints[randomSpawnPositionNumber].position, Quaternion.identity);
        instans.transform.SetParent(GroupEnemy);
    }
}
