using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class DetectCollisions : MonoBehaviour
{
    public SavedManager saveManager;
    public static int healthValue = 3;
    public static int scoreVal = 0;
    public TMP_Text scoreText;
    public MoveForward moveScript;
    public SoundSFX soundScript;
    public GameManager gameManager;


    void Start()
    {
        Time.timeScale = 1f;
        saveManager = GameObject.Find("SavedManager").GetComponent<SavedManager>();
        moveScript = GetComponent<MoveForward>();
        soundScript = FindFirstObjectByType<SoundSFX>();

        // score
        scoreText = GameObject.Find("ScoreTXT").GetComponent<TMP_Text>();
        scoreText.text = "" + scoreVal;

        // game over
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    void OnTriggerEnter(Collider other)
    {

        
        // check ourselves
        if(CompareTag("Player"))
        {
            if (other.CompareTag("DangerBullet") || other.CompareTag("SaveBullet"))
            {
            // ignore ourselves
                return;
            }


            // omg the problem was rigid body
            // Now lets figure out what it was that touched us
            // was it a dog?
            if(other.CompareTag("Dog"))
            {
                // ignore lost player
                if(gameManager.IsGameOver())
                {
                    return;
                }

                // run away good boy
                //Debug.Log("run away dog logic here");
                DogRunaway(other.gameObject);
                soundScript.PlayDogEscape();

            }
            else if (other.CompareTag("Catcher"))
            {
                // ignore lost player
                if(gameManager.IsGameOver())
                {
                    return;
                }

                // damage turret or player logic here
                // are we out of hearts on this hit? if so.. 
                HurtPlayer();

                // get rid of the enemy i suppose
                Destroy(other.gameObject);
                

            }
        }

        // check if bullet hit something
        else if(other.CompareTag("DangerBullet") || other.CompareTag("SaveBullet"))
        {

            // disable bullet
            other.gameObject.SetActive(false);

            // bullet hit catcher
            if (CompareTag("Catcher"))
            {
                
                if(other.CompareTag("DangerBullet"))
                {
                    //kill the catcher
                    Destroy(gameObject);
                    soundScript.PlayCatcherHurt();
                }

                // if we tried to save him...
                else if (other.CompareTag("SaveBullet"))
                {
                    //Debug.Log("tried to save catcher");
                    //HurtPlayer(); // maybe change to speed up the enemy??

                    // speed him up instead
                    moveScript.speed *= 2;
                    soundScript.PlayCatcherSpeedUp();

                }
            }

            // dog?
            if (CompareTag("Dog"))
            {

                // save the dog
                if(other.CompareTag("SaveBullet"))
                {
                        
                    //save the dog
                    saveManager.SaveIt(gameObject);
                    soundScript.PlayDogCatch();

                    //score
                    scoreVal++;

                    if(scoreVal == 101) // 101
                    {
                        gameManager.SetGameOverTXT("YOU WIN!");
                        gameManager.SetGameOver(true);
                    }

                    scoreText.text = "" + scoreVal;

                }

                else if (other.CompareTag("DangerBullet"))
                {
                    // mistake! dont hurt pups!!
                    HurtDog();
                }
            }
        }
    }

    public void HurtPlayer()
    {

        // sound
        soundScript.PlayPlayerHurt();

        if (healthValue == 1)
        {
            // lose!!
            //Debug.Log("game over");
            Image hpPic = GameObject.Find("Heart " + healthValue).GetComponent<Image>();
            hpPic.enabled = false;

            gameManager.SetGameOverTXT("YOU LOSE!");
            gameManager.SetGameOver(true);
            return;
        }
        else
        {
            // lose a heart!
            Image hpPic = GameObject.Find("Heart " + healthValue).GetComponent<Image>();
            hpPic.enabled = false;
            healthValue--;
        }
    }
    public void HurtDog()
    {
        
        // TODO take away a life! or health?
        //Debug.Log("tried to kill dog");
        soundScript.PlayDogHurt();
        HurtPlayer();
        DogRunaway(gameObject);
    }

    public void DogRunaway(GameObject doggo)
    {
        FadeOut fader = doggo.GetComponentInChildren<FadeOut>();
        if (fader != null)
        {
            fader.FadeIt();
        }

        // turn the dog as it vanishes
        doggo.transform.Rotate(0, 90, 0);

        // no more interactions
        DisableInteraction(doggo);
    }

    public void DisableInteraction(GameObject obj)
    {
        Collider dogCollider = obj.GetComponent<Collider>();
        if (dogCollider != null)
        {
            dogCollider.enabled = false;
        }
    }

}


/* TODO:
x sfx
- new central turret-- i cand to it, i hate it, i give up
x have dog run away if touch player
x re-adjust spawning locations
x add background to main menu
x DVD logo-fy the playpens
x Score / 101
x Game over screen
x bgm
- touch up website
*/