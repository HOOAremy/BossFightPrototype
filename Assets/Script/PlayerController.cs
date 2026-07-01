using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float playerSpeed = 10f;
    [SerializeField] private float playerMaxhp = 100f;
    [SerializeField] private Image HpFill;

    float playerCurrenthp;
    private Rigidbody2D rb;
    private Vector2 move;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCurrenthp = playerMaxhp;
    }

    // Update is called once per frame
    void Update()
    {
        move = PlayerMovement();
    }

    private Vector2 PlayerMovement()
    {
        Keyboard kb = Keyboard.current;
        float x = (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f);
        float y = (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f);
        return new Vector2(x, y).normalized;
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = move * playerSpeed; 
    }

    public void PlayerTakeDamage(float Damage)
    {
        playerCurrenthp -= Damage;
        UpdateHPbar();
    }

    void UpdateHPbar()
    {
        HpFill.fillAmount = playerCurrenthp / playerMaxhp;
    }
}
