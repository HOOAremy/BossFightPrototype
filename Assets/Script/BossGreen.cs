using UnityEngine;
using UnityEngine.UI;
using System.Collections;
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
    [SerializeField] private int Skill2Speed;
    [SerializeField] private Transform playerPosition;
    private bool isDashing;

    float currentHP;
    private bool changePhase = true;
    bool phase2 = true;
    bool Skill2Active = false;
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

    IEnumerator AttackLoop1()
    {
        while (changePhase)
        {
            yield return new WaitForSeconds(attackInterval);

            int choice = Random.Range(0, 7);
            if (choice < 4)
            {
                StartCoroutine(Skill1_1());
            }/*
            else if (choice < 6 )
            {
                StartCoroutine(Skill2_1());
            } 
            else
            {

            } */
            yield return new WaitForSeconds(2f);
        }
    }IEnumerator Skill1_1()
    {
        //Caution
        BossSmile.SetActive(true);
        yield return new WaitForSeconds(0.4f);
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        Invoke(nameof(HideSmile),1f);
    }/*IEnumerator Skill2_1()
    {
        StartCoroutine(Shake());
        BossSmile.SetActive(true);
        StartCoroutine(BossDash());

        ;
    }*/IEnumerator Shake()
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
    }/*IEnumerator BossDash()
    {
        isDashing = true;
        Vector2 Target = playerPosition.position;
        Vector2 dir = (Target - (Vector2)transform.position)
    }*/
    public void TakeDamage(float damage)
    {
        currentHP -= damage;
        Debug.Log(currentHP);
        UpdateHPbar();
    }
    void UpdateHPbar()
    {
        HPfill.fillAmount = currentHP / maxHP;
    }
    void ChangePhase()
    {
        changePhase = false;
    }
    void HideSmile()
    {
        BossSmile.SetActive(false);
    }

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
}
