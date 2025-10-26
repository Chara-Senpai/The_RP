using UnityEngine;

public class BulletScript : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 3f;
    private Color bulletColor;
    private SpriteRenderer rend;

    void Start()
    {
        rend = GetComponent<SpriteRenderer>();
        rend.color = bulletColor;

        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        if (GameManager.Instance.isGameOver) return;

        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }

    public void SetColor(Color color)
    {
        bulletColor = color;
        if (rend != null)
            rend.color = color;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Color enemyColor = other.GetComponent<SpriteRenderer>().color;
            if (enemyColor == bulletColor)
            {
                Destroy(other.gameObject);
            }
            Destroy(gameObject);
        }
    }
}
