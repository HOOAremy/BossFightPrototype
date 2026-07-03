using UnityEngine;

public class BossBulletScript : MonoBehaviour
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private int damage = 20;
    Vector2 Real;
    Vector2 parryDirection;

    //Parry
    bool parry = false;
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
        if (!parry) rb.linearVelocity = Real * speed;
        else rb.linearVelocity = parryDirection * speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player") && !parry)
        {
            PlayerController playerHP = other.GetComponent<PlayerController>();
            playerHP.PlayerTakeDamage(damage);
            if (!playerHP.isDashing) {
                Destroy(gameObject);
            }
        } else if (other.gameObject == GameObject.FindWithTag("Boss") && parry)
        {
            BossGreen bossgreenHP = other.GetComponent<BossGreen>();
            bossgreenHP.TakeDamage(damage*1.5f);
            Destroy(gameObject);
        }
    }

    public void Parry(Vector2 facing)
    {
        parry = true;
        parryDirection = facing;
    }

}
