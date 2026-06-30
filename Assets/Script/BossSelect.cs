using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class BossSelect : MonoBehaviour
{
    [SerializeField] private GameObject[] circles;
    bool enter;
    private int index = 1;
    private int BossLock;

    public enum BossIndex
    {
        Enter, Lobby, Boss1, Boss2
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BossLock = PlayerPrefs.GetInt("BossLock", 2);
        ShowHighlight();
    }

    // Update is called once per frame
    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;
        if (kb.dKey.wasPressedThisFrame || kb.rightArrowKey.wasPressedThisFrame)
        {
            index++;
            if (index > BossLock) index -= 1;
            ShowHighlight();
        }
        if (kb.aKey.wasPressedThisFrame || kb.leftArrowKey.wasPressedThisFrame)
        {
            index--;
            if (index < 1) index += 1;
            ShowHighlight();
        }
        string SelectName = circles[index].name;
        if (kb.enterKey.wasPressedThisFrame || enter)
        {
            SceneManager.LoadScene(SelectName);
        }

    }

    void ShowHighlight()
    {
        for (int i = 1; i < circles.Length; i++)
        {
            Transform hightlight = circles[i].transform.Find("Highlight");
            hightlight.gameObject.SetActive(i == index);
        }

    }

    public void ClickSelect (BossIndex Circleindex)
    {
        if ( Circleindex != 0)
        {
            index = (int)Circleindex;
            ShowHighlight();
        }
        else enter = true;
    }
}
