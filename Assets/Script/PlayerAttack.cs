using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerAttack : MonoBehaviour
{
    [SerializeField] Transform attackPoint;
    [SerializeField] private float attackRange = 0.5f;
    [SerializeField] private GameObject SwordAnimation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SwordAnimation.gameObject.SetActive(true);
    }
    // Update is called once per frame

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
