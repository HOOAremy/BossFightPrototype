using UnityEngine;
using UnityEngine.InputSystem;

public class SwordAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float attackCooldown = 0.3f;
    [SerializeField] private Camera cam;
    [SerializeField] private float coneAngle = 80f;
    [SerializeField] private float angleOffset = -90f;
    [SerializeField] Transform slashPivot;
    private float lastAttackTime;
    [SerializeField] Transform attackPoint;
    [SerializeField] private float attackRange = 2.5f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private LayerMask Enemy;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale == 0f) return;
        Mouse mouse = Mouse.current;
        if (mouse == null) return;
        if (mouse.leftButton.wasPressedThisFrame)
        {
            Vector2 dir = facing();
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            slashPivot.rotation = Quaternion.Euler(0, 0, angle + angleOffset);
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                animator.SetTrigger("Attack");
                lastAttackTime = Time.time;
            }
        }
    }

    public void Attack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, Enemy);
        foreach (Collider2D hit in hits)
        {
            Vector2 EnemyFacing = hit.transform.position - transform.position;
            BossGreen boss = hit.GetComponent<BossGreen>();

            if (Vector2.Angle(EnemyFacing, facing()) <= coneAngle)
            {
                if (boss != null)
                {
                    boss.TakeDamage(damage);
                }
            }
        }
    }

    Vector2 facing()
    {
        Vector2 mouseScreen = Mouse.current.position.ReadValue();
        Vector3 mouseWorld = cam.ScreenToWorldPoint(mouseScreen);
        return ((Vector2)mouseWorld - (Vector2)transform.position).normalized;
    }
}
