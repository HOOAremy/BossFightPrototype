using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class BossFIghtUI : MonoBehaviour
{
    [SerializeField] private GameObject ESC;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;
        if (kb.escapeKey.wasPressedThisFrame)
        {
            ESC.gameObject.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void Resume()
    {
        ESC.gameObject.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Lobby()
    {
        SceneManager.LoadScene("Lobby");
        Time.timeScale = 1f;
    }

    public void TryAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
