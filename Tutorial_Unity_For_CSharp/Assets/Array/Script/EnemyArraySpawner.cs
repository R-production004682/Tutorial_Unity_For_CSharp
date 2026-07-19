using UnityEngine;

public class EnemyArraySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform[] spawnPoints;

    private void Start()
    {
        // 配列の長さ分だけ敵を生成する
        for (var i = 0; i < spawnPoints.Length; i++)
        {
            Instantiate(
                enemyPrefab, 
                spawnPoints[i].position, 
                Quaternion.identity);
        }
    }
}
