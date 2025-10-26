using UnityEngine;

public class EnemySpawner : MonoBehaviour
{

    public GameObject enemyPF;
    public float spawnInterval = 2f;
    public float spawnRadius = 6f;

    private Transform player;

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        InvokeRepeating(nameof(SpawnEnemy), 1f, spawnInterval);
    }

    void SpawnEnemy()
{
    if (GameManager.Instance.isGameOver) return;

    Vector2 spawnPos = (Vector2)player.position + Random.insideUnitCircle * spawnRadius;
    GameObject enemy = Instantiate(enemyPF, spawnPos, Quaternion.identity);

    ColorScirpt colorManager = ColorScirpt.Instance;

    int playerColorIndex = -1;
    for (int i = 0; i < colorManager.availableColors.Length; i++)
    {
        if (colorManager.availableColors[i] == colorManager.curColor)
        {
            playerColorIndex = i;
            break;
        }
    }

    int enemyIndex;
        do
        {
            enemyIndex = Random.Range(0, colorManager.availableColors.Length);
        } while (enemyIndex == playerColorIndex && colorManager.availableColors.Length > 1);

        Color enemyColor = colorManager.availableColors[enemyIndex];

        EnemyScript es = enemy.GetComponent<EnemyScript>();
        es.enemyColor = enemyColor; // assign to the script
    }  
}
