using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerAttack : MonoBehaviour
{
    [SerializeField] Transform attackPoint;
    [SerializeField] private float attackRange = 0.5f;
    [SerializeField] private LayerMask Enemy;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float coneAngle = 120f;
    [SerializeField] private Camera cam;
    [SerializeField] private GameObject SwordAnimation;
    [SerializeField] private float angleOffset = 0f;
    [SerializeField] Transform slashPivot;
    [SerializeField] private float AttackDelay = 0.3f;

    float AttackLock = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SwordAnimation.gameObject.SetActive(true);
    }
    // Update is called once per frame
    void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null) return;
        if (mouse.leftButton.wasPressedThisFrame)
        {
            Vector2 dir = facing();
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            slashPivot.rotation = Quaternion.Euler(0, 0, angle + angleOffset);
            if (Time.time >= AttackLock)
            {
                Attack();
                AttackLock = Time.time + AttackDelay;
            }
        }

    }

    void Attack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, Enemy);
        foreach (Collider2D hit in hits){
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

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }

    Vector2 facing()
    {
        Vector2 mouseScreen = Mouse.current.position.ReadValue();
        Vector3 mouseWorld = cam.ScreenToWorldPoint(mouseScreen);
        return ((Vector2)mouseWorld - (Vector2)transform.position).normalized;
    }

}
