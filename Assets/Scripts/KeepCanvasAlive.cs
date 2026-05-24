using UnityEngine;

public class KeepCanvasAlive : MonoBehaviour
{
    private static KeepCanvasAlive instance;

    void Awake()
    {
        // Check if a copy of this Canvas already exists in the game
        if (instance != null && instance != this)
        {
            Destroy(gameObject); // Destroy the duplicate
            return;
        }

        // Set this object as the permanent instance
        instance = this;
        
        // Tell Unity not to destroy this object when changing scenes
        DontDestroyOnLoad(gameObject);
    }
}
