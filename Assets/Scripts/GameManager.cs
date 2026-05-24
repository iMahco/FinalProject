using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public GameObject defeatCanvas;

    public bool gameOver = false;
    public TMP_Text gameOverText;

    void Awake()
    {
        // Make sure only one Manager exists
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        
    }



    void Update()
    {

        if(defeatCanvas == null)
        {
            return;
        }

        // set defeat?
        defeatCanvas.SetActive(IsGameOver());
    }

    public bool IsGameOver()
    {
        return gameOver;
    }

    public void Reset()
    {

        // reset state
        gameOver = false;

        // and values
        DetectCollisions.healthValue = 3;
        DetectCollisions.scoreVal = 0;

        // Reload the scene
        SceneManager.LoadScene(1);
    }

    public void SetGameOver(Boolean b)
    {
        gameOver = b;
    }
    public void SetGameOverTXT(string txt)
    {
        gameOverText.text = txt;
    }


}
