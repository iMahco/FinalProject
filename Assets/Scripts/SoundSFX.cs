using UnityEngine;

public class SoundSFX : MonoBehaviour
{

    public AudioSource audioSrc;
    public AudioClip dogEscapeSFX; // DM-CGS-07
    public AudioClip dogHarmedSFX; // DM-CGS-25
    public AudioClip dogCaughtSFX; // DM-CGS-21
    public AudioClip catcherSpeedUpSFX; // DM-CGS-39
    public AudioClip catcherHarmedSFX; // DM-CGS-50
    public AudioClip playerHarmedSFX; // DM-CGS-34
    public AudioClip victorySFX; // DM-CGS-12
    public AudioClip defeatSFX; // DM-CGS-23
    public AudioClip shootSaveSFX; // DM-CGS-32
    public AudioClip shootHarmSFX; // DM-CGS-03
    public void PlayDogEscape()
    {
        audioSrc.PlayOneShot(dogEscapeSFX);
    }
    public void PlayDogHurt()
    {
        audioSrc.PlayOneShot(dogHarmedSFX);
    }
    public void PlayDogCatch()
    {
        audioSrc.PlayOneShot(dogCaughtSFX);
    }
    public void PlayCatcherSpeedUp()
    {
        audioSrc.PlayOneShot(catcherSpeedUpSFX);
    }
    public void PlayCatcherHurt()
    {
        audioSrc.PlayOneShot(catcherHarmedSFX);
    }
    public void PlayPlayerHurt()
    {
        audioSrc.PlayOneShot(playerHarmedSFX);
    }
    public void PlayVictory()
    {
        audioSrc.PlayOneShot(victorySFX);
    }
    public void PlayDefeat()
    {
        audioSrc.PlayOneShot(defeatSFX);
    }
    public void PlayShootSave()
    {
        audioSrc.PlayOneShot(shootSaveSFX);
    }
    public void PlayShootHurt()
    {
        audioSrc.PlayOneShot(shootHarmSFX);
    }

}
