using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum FacingDirection
{
    North, South, East, West
}
public class PlayerController : MonoBehaviour
{
    private float horizontalInput;
    private float verticalInput;
    public GameObject projectilePrefab;
    public FacingDirection facingDirection = FacingDirection.North;
    public SoundSFX soundScript;
    public GameManager gameManager;

    void Start()
    {
        soundScript = FindFirstObjectByType<SoundSFX>();
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {

        if(gameManager.IsGameOver())
        {
            return;
        }

        // Player movement left to right
        horizontalInput = Input.GetAxisRaw("Horizontal");

        // instant turn to that location
        if(horizontalInput > 0)
        {
            transform.rotation = Quaternion.Euler(0, 90, 0);
            facingDirection = FacingDirection.East;
        }
        else if(horizontalInput < 0)
        {
            transform.rotation = Quaternion.Euler(0, -90, 0);
            facingDirection = FacingDirection.West;
        }

        // do it again but for up/down
        verticalInput = Input.GetAxisRaw("Vertical");
        if (verticalInput > 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0); 
            facingDirection = FacingDirection.North;
        }
        else if (verticalInput < 0)
        {
            transform.rotation = Quaternion.Euler(0, 180, 0);  
            facingDirection = FacingDirection.South;  
        }

        // leftclick = shoot harm
        if (Input.GetMouseButtonDown(0))
        {
            ShootHarm();
        }

        // spacebar = shoot safety
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ShootSave();
        }
    }

    public void ShootHarm()
    {
        // Get an object object from the pool
        GameObject pooledProjectile = ObjectPooler.SharedInstance.GetDangerBulletObject();

        // as long as we /have/ an object..
        if (pooledProjectile != null)
        {
            pooledProjectile.SetActive(true); // activate it
            pooledProjectile.transform.position = new Vector3(transform.position.x, 1.0f, transform.position.z); // position it at player

            // set the direction to go
            MoveForward move = pooledProjectile.GetComponent<MoveForward>();
            move.SetDirection(facingDirection);

            soundScript.PlayShootHurt();

        }
    }

    public void ShootSave()
    {
        GameObject pooledProjectile = ObjectPooler.SharedInstance.GetSavingBulletObject();

        // as long as we /have/ an object..
        if (pooledProjectile != null)
        {
            pooledProjectile.SetActive(true); // activate it
            pooledProjectile.transform.position = new Vector3(transform.position.x, 1.0f, transform.position.z); // position it at player

            // set the direction to go
            MoveForward move = pooledProjectile.GetComponent<MoveForward>();
            move.SetDirection(facingDirection);

            soundScript.PlayShootSave();

        }
    }
}
