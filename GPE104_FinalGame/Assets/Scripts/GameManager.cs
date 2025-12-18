using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager core;

    [Header("Scenes")]
    public GameObject startScreen;
    public GameObject gameplay;

    [Header("Score")]
    public int Treasure = 0;


    private void Awake()
    {
        if (core == null)
        {
            core = this;
        }
        else
        {
            Destroy(gameObject);
        }


    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartScreen();
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            QuitGame();
        }
    }

    private void DeactivateScenes()
    {
        startScreen.SetActive(false);
        gameplay.SetActive(false);
    }
    public void StartScreen()
    {
        DeactivateScenes();
        startScreen.SetActive(true);
    }

    public void StartGameplay()
    {
        DeactivateScenes();
        gameplay.SetActive(true);
    }
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("QuitGame");
    }
}
