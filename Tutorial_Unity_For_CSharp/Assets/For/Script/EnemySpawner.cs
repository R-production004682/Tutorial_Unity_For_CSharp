using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int enemyCount = 3;

    private void Start()
    {
        // 敵を3体生成する
        for (var i = 0; i < enemyCount; i++)
        {
            var spawnPosition = new Vector3(i * 2, 0 , 0);
            Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        }
    }
}
