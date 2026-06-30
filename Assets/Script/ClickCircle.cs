using UnityEngine;
using UnityEngine.InputSystem;
using static BossSelect;
public class ClickCircle : MonoBehaviour
{
    [SerializeField] private BossSelect bossselect;
    [SerializeField] private BossIndex myboss;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnMouseDown()
    {
        bossselect.ClickSelect(myboss);
    }
}
