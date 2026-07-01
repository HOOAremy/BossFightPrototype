using UnityEngine;

public class BossBulletScript : MonoBehaviour
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private int damage = 20;
    Vector2 Real;

    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Vector2 playerDirection = GameObject.FindWithTag("Player").transform.position;
        Vector2 bossDirection = transform.position;
        Real = (playerDirection - bossDirection).normalized;
        Destroy(gameObject, 20);
    }

    void FixedUpdate()
    {
        if (Time.timeScale == 0) return;
        rb.linearVelocity = Real * speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            PlayerController playerHP = other.GetComponent<PlayerController>();
            playerHP.PlayerTakeDamage(damage);
            if (!playerHP.isDashing) {
                Destroy(gameObject);
            }
        }
    }

}
