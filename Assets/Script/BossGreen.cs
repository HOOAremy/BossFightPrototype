using UnityEngine;

public class BossGreen : MonoBehaviour
{
    [SerializeField] private float hp = 1000f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale == 0f) return;
    }

    public void TakeDamage(float damage)
    {
        hp -= damage;
        Debug.Log(hp);
    }
}
