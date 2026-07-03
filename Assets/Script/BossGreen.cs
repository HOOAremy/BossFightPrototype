using System.Collections;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
public class BossGreen : MonoBehaviour
{
    [SerializeField] private float maxHP = 500f;
    [SerializeField] private Image HPfill;
    [SerializeField] private float attackInterval = 2f;
    [SerializeField] private GameObject bulletPrefab;

    //face smile
    [SerializeField] private GameObject BossSmile;

    //shake
    [SerializeField] private float shakeDuration = 1f;
    [SerializeField] private float shakeStrength = 0.1f;

    //skill2
    [SerializeField] private int skill2Speed = 15;
    [SerializeField] private Transform playerPosition;
    [SerializeField] private int Skill2Damage = 30;
    private bool alreadyGetAttack2 = false;
    public bool Skill2Attack = false;
    //Skill2parry
    [SerializeField] private float knockbackDuration = 0.15f;
    float knockbackTimer = 0f;
    int Skill2Parry = 0;
    public bool DashGetParry = false;
    Vector2 parryDirection;
    
    float currentHP;
    private bool changePhase = true;
    bool phase2 = true;
    Rigidbody2D rb;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHP = maxHP;
        StartCoroutine(AttackLoop1());
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;
        if (currentHP <= 0 && phase2)
        {
            phase2 = false;
            currentHP = 500f;
            UpdateHPbar();
            ChangePhase();
            StartCoroutine(AttackLoop2());
        }
        //if (currentHP <= 0 && !phase2) { show win UI}

    }

    private void FixedUpdate()
    {
        if (DashGetParry && knockbackTimer <= knockbackDuration)
        {
            rb.linearVelocity = parryDirection * skill2Speed;
            knockbackTimer += Time.fixedDeltaTime;
        }
        else if (DashGetParry && knockbackTimer >= knockbackDuration)
        {
            rb.linearVelocity = Vector2.zero;
            knockbackTimer = 0f;
            DashGetParry = false;
        }
    }

    IEnumerator AttackLoop1()
    {
        while (changePhase)
        {
            yield return new WaitForSeconds(attackInterval);

            int choice = Random.Range(0, 7);
            if (choice < 4)
            {
                yield return StartCoroutine(Skill1_1());
            }
            else if (choice < 6 )
            {
                yield return StartCoroutine(Skill2_1());
            } /*
            else
            {

            } */
        }
    }IEnumerator Skill1_1()
    {
        //Caution
        BossSmile.SetActive(true);
        yield return new WaitForSeconds(0.4f);
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        Invoke(nameof(HideSmile),1f);
    }IEnumerator Skill2_1()
    {
        yield return StartCoroutine(Shake());
        BossSmile.SetActive(true);
        yield return StartCoroutine(BossDash()); yield return new WaitForSeconds(0.8f); BossSmile.SetActive(true);
        yield return StartCoroutine(BossDash()); yield return new WaitForSeconds(0.8f); BossSmile.SetActive(true);
        yield return StartCoroutine(BossDash()); Skill2Parry = 0;
    }IEnumerator Shake()
    {
        Vector3 originalPos = transform.localPosition;
        float elapsed = 0f;
        while (elapsed < shakeDuration)
        {
            if (Time.timeScale == 0f) { yield return null; continue; }
            float offsetX = Random.Range(-1f, 1f) * shakeStrength;
            float offsetY = Random.Range(-1f, 1f) * shakeStrength;
            transform.localPosition = originalPos + new Vector3(offsetX, offsetY, 0f);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = originalPos;
    }
    IEnumerator BossDash()
    {
        Skill2Attack = true;
        Vector2 Target = playerPosition.position;
        Vector2 dir = (Target - (Vector2)transform.position).normalized;
        rb.linearVelocity = dir * skill2Speed;
        float distance = Vector2.Distance(transform.position, Target);
        float duration = distance / skill2Speed;
        float t = 0f;
        while (t < duration+0.1 && Skill2Attack)
        {
            t += Time.deltaTime;
            yield return null;
        }
        rb.linearVelocity = Vector2.zero;   
        Skill2Attack = false;
        alreadyGetAttack2 = false;
        HideSmile();
    }
    public void TakeDamage(float damage)
    {
        currentHP -= damage;
        Debug.Log(currentHP);
        UpdateHPbar();
    }
    void UpdateHPbar(){ HPfill.fillAmount = currentHP / maxHP; }
    void ChangePhase(){ changePhase = false; }
    void HideSmile(){ BossSmile.SetActive(false); }

    IEnumerator AttackLoop2()
    {
        while (changePhase)
        {
            yield return new WaitForSeconds(attackInterval);

            int choice = Random.Range(0, 1);
            if (choice == 0)
            {
                StartCoroutine(Skill1_2());
            } /*
            else
            {
                StartCoroutine(Skill2_2());
            } */
            yield return new WaitForSeconds(0.7f);
        }
    } IEnumerator Skill1_2()
    {
        //Caution
        BossSmile.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        Invoke(nameof(HideSmile), 0.7f);
    }/*IEnumerator Skill2_1()
    {

    } */
    private void OnCollisionStay2D(Collision2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player") && Skill2Attack && !alreadyGetAttack2)
        {
            PlayerController playerHP = other.gameObject.GetComponent<PlayerController>();
            playerHP.PlayerTakeDamage(Skill2Damage);
            alreadyGetAttack2 = true;
        }
    }

    public void BossGetParry(Vector2 facing)
    {
        DashGetParry = true;
        parryDirection = facing;
        Skill2Parry += 1;
        if (Skill2Parry == 3)
        {
            TakeDamage(Skill2Damage * 1.5f);
        }
    }
}
