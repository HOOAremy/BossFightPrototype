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

    //parry
    bool SlashcanParry = false;
    bool EcanParry = false;
    float parryTimer = 0f;
    [SerializeField] private float parryCooldown = 1f;
    [SerializeField] private GameObject parryAnimation;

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

        if (mouse.leftButton.wasPressedThisFrame && Time.time >= lastAttackTime + attackCooldown)
        {
            Vector2 dir = facing();
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            slashPivot.rotation = Quaternion.Euler(0, 0, angle + angleOffset);
            animator.SetTrigger("Attack");
            lastAttackTime = Time.time;
        }
        if (SlashcanParry)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, Enemy);
            foreach (Collider2D hit in hits)
            {
                Vector2 EnemyFacing = hit.transform.position - transform.position;
                BossBulletScript bossbullet = hit.GetComponent<BossBulletScript>();
                BossGreen boss = hit.GetComponent<BossGreen>();
                if (Vector2.Angle(EnemyFacing, facing()) <= coneAngle)
                {
                    if (bossbullet != null) bossbullet.Parry(facing());
                    if (boss != null && boss.Skill2Attack == true) { boss.BossGetParry(facing()); SlashcanParry = false; } 
                }
            }
        }
        if (Keyboard.current.eKey.wasPressedThisFrame && parryTimer >= parryCooldown)
        {
            animator.SetTrigger("Parry");
            parryTimer = 0;
        }
        if (EcanParry)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, Enemy);
            foreach (Collider2D hit in hits)
            {
                BossBulletScript bossbullet = hit.GetComponent<BossBulletScript>();
                BossGreen boss = hit.GetComponent<BossGreen>();
                if (bossbullet != null) bossbullet.Parry(facing());
                if (boss != null && boss.Skill2Attack == true) { boss.BossGetParry(facing()); EcanParry = false; }
            }
        }
        parryTimer += Time.deltaTime; 
    }

    public void Attack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, Enemy);
        foreach (Collider2D hit in hits)
        {
            Vector2 EnemyFacing = hit.transform.position - transform.position;
            BossGreen boss = hit.GetComponent<BossGreen>();
            BossBulletScript bossbullet = hit.GetComponent<BossBulletScript>();
            if (Vector2.Angle(EnemyFacing, facing()) <= coneAngle)
            {
                if (boss != null) boss.TakeDamage(damage);
                if (bossbullet != null) bossbullet.Parry(facing());
            }
        }
    }
    public void SlashparryStart(){ SlashcanParry = true; }
    public void SlashparryEnd(){ SlashcanParry = false; }

    public void EparryEnd(){ EcanParry = false; }
    public void EparryStart() { EcanParry = true; }
    Vector2 facing()
    {
        Vector2 mouseScreen = Mouse.current.position.ReadValue();
        Vector3 mouseWorld = cam.ScreenToWorldPoint(mouseScreen);
        return ((Vector2)mouseWorld - (Vector2)slashPivot.position).normalized;
    }

    public void ParryAnimationStart(){ parryAnimation.SetActive(true); }
    public void ParryAnimationEnd(){ parryAnimation.SetActive(false); }
}
