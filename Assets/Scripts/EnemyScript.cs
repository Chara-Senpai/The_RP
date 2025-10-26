using UnityEngine;

public class EnemyScript : MonoBehaviour
{
public float speed = 2f;
    [HideInInspector] public Color enemyColor;
    private Transform player;

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        GetComponent<SpriteRenderer>().color = enemyColor;
    }

    void Update()
    {
        if (GameManager.Instance.isGameOver) return;

        transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, player.position) < 0.5f)
        {
            GameManager.Instance.GameOver();
        }
    }
}
