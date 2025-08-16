using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private Enemy _enemyPrefab;
    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private float _spawnInterval = 2f;

    private bool _isActive = true;

    private void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (_isActive)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(_spawnInterval);
        }
    }

    private void SpawnEnemy()
    {
        var randomSpawnPoint = _spawnPoints[Random.Range(0, _spawnPoints.Length)];

        var enemyPositionX = randomSpawnPoint.position.x;
        var enemyPositionY = 1f;
        var enemyPositionZ = randomSpawnPoint.position.z;

        var enemySpawnPosition = new Vector3(enemyPositionX, enemyPositionY, enemyPositionZ);
        var enemyRandomRotation = Quaternion.Euler(new Vector3(0, Random.Range(0, 360), 0));

        var newEnemy = Instantiate(_enemyPrefab, enemySpawnPosition, enemyRandomRotation);
    }
}
