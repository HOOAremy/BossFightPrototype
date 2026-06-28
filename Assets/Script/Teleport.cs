using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Teleport : MonoBehaviour
{
    [SerializeField] private string SceneLoad = "BossLobby";
    [SerializeField] private GameObject ClickButton;

    private bool PlayerInRange = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (PlayerInRange && Keyboard.current.enterKey.isPressed)
        {
            SceneManager.LoadScene(SceneLoad);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerInRange = true;
            if (ClickButton != null) ClickButton.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerInRange = false;
            if (ClickButton != null) ClickButton.SetActive(false);
        }
    }
}
