using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections;
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float playerSpeed = 10f;
    [SerializeField] private float playerMaxhp = 100f;
    [SerializeField] private Image HpFill;
    Keyboard kb = Keyboard.current;
    Vector2 lastMove;

    //dashing
    [SerializeField] private float dashDuration = 0.3f;
    [SerializeField] private int dashSpeed = 15;
    [SerializeField] private GameObject Remilia;
    [SerializeField] private float dashCooldown = 1f;
    public bool isDashing = false;
    private float dashTimeCount;


    float playerCurrenthp;
    private Rigidbody2D rb;
    private Vector2 move;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCurrenthp = playerMaxhp;
    }

    void Update()
    {
        if (!isDashing) move = PlayerMovement();
        if (kb.spaceKey.wasPressedThisFrame && dashTimeCount >= dashCooldown)
        {
            StartCoroutine(Dashing());
        }
        dashTimeCount += Time.deltaTime;
    }
    IEnumerator Dashing()
    {
        Remilia.gameObject.SetActive(true);
        dashTimeCount = 0f;
        isDashing = true;
        playerSpeed += dashSpeed;
        yield return new WaitForSeconds(dashDuration);
        playerSpeed -= dashSpeed;
        isDashing = false;
        Remilia.gameObject.SetActive(false);
    }
    private Vector2 PlayerMovement()
    {
        float x = (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f);
        float y = (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f);
        if (new Vector2(x, y).normalized != Vector2.zero) lastMove = new Vector2(x, y).normalized;
        return new Vector2(x, y).normalized;
    }

    private void FixedUpdate()
    {
        if (!isDashing) rb.linearVelocity = move * playerSpeed;
        else rb.linearVelocity = lastMove * playerSpeed;
    }

    public void PlayerTakeDamage(float Damage)
    {
        if (isDashing) return;
        playerCurrenthp -= Damage;
        UpdateHPbar();
    }

    void UpdateHPbar()
    {
        HpFill.fillAmount = playerCurrenthp / playerMaxhp;
    }


}
