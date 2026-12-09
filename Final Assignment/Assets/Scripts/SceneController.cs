using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class SceneController : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public static void LoadTitleScreen()
    {
        SceneManager.LoadScene("TitleScreen");
    }

    public static void LoadWinScreen()
    {
        SceneManager.LoadScene("WinScreen");
    }

    public static void LoadLoseScreen()
    {
        SceneManager.LoadScene("LoseScreen");
    }
    public static void LoadGameScreen()
    {
        SceneManager.LoadScene("Game");
    }
}
