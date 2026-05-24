using UnityEngine;

public class MusicManager : MonoBehaviour
{

    public static MusicManager instance;
    public AudioSource audioSrc;
    public AudioClip songSrc;

    void Awake()
    {
        // Make sure only one MusicManager exists
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        PlayMusic();
    }

    public void PlayMusic()
    {
        audioSrc.clip = songSrc;
        audioSrc.Play();
    }
}
