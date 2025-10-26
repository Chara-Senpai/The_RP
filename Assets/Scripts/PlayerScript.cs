using UnityEngine;

public class PlayerScript : MonoBehaviour
{public Color curColor { get; private set; }
    public GameObject bulletPF;
    public Transform Gun;
    public float shootInterval = 1f;
    private float shootTimer;

    public float range = 5f;
    public SpriteRenderer bodyRenderer;
    public SpriteRenderer barrelRenderer;
    public Transform barrelPivot;
    public SpriteRenderer rangeRing; // assign a circular ring sprite

    void Start()
    {
        curColor = ColorScirpt.Instance.curColor;
        bodyRenderer.color = curColor;
        barrelRenderer.color = curColor;

        if(rangeRing != null)
        {
            rangeRing.transform.localScale = Vector3.one * range * 2f; // diameter
        }
    }

    void Update()
    {
        if (GameManager.Instance.isGameOver) return;

        if (Input.GetMouseButtonDown(0)) // click anywhere on screen
        {
            ColorScirpt.Instance.ChangeColor();
            curColor = ColorScirpt.Instance.curColor;

            bodyRenderer.color = curColor;
            barrelRenderer.color = curColor;
        }

        GameObject nearest = GetNearestEnemyInRange();
        if (nearest != null)
        {
            RotateBarrel(nearest.transform.position);

            shootTimer += Time.deltaTime;
            if (shootTimer >= shootInterval)
            {
                Shoot();
                shootTimer = 0f;
            }
        }
    }

    GameObject GetNearestEnemyInRange()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject nearest = null;
        float minDist = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            float dist = Vector2.Distance(transform.position, enemy.transform.position);
            if (dist < minDist && dist <= range)
            {
                minDist = dist;
                nearest = enemy;
            }
        }

        return nearest;
    }

    void RotateBarrel(Vector3 targetPos)
    {
        Vector3 dir = targetPos - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f; 
        barrelPivot.rotation = Quaternion.Euler(0, 0, angle);
    }

    void Shoot()
    {
        GameObject bullet = Instantiate(bulletPF, Gun.position, Gun.rotation);
        bullet.GetComponent<BulletScript>().SetColor(curColor);
    }
}
