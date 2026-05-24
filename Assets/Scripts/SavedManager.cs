using System;
using System.Collections.Generic;
using UnityEngine;

public class SavedManager : MonoBehaviour
{

    public int saveLoc = 0;
    public int totalSaved = 0;
    public List<GameObject> fieldOne;
    public List<GameObject> fieldTwo;
    public List<GameObject> fieldThree;
    public List<GameObject> fieldFour;

    // bouncing zones
    public FenceZone zone1;
    public FenceZone zone2;
    public FenceZone zone3;
    public FenceZone zone4;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fieldOne = new List<GameObject>();
        fieldTwo = new List<GameObject>();
        fieldThree = new List<GameObject>();
        fieldFour = new List<GameObject>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SaveIt(GameObject pet)
    {

        MoveForward moveScript = pet.GetComponent<MoveForward>();

        moveScript.enabled = false;

        PlayPenBouncing playPenScript = pet.GetComponent<PlayPenBouncing>();

        // DEBUG: make them stop moving in play pen for now, fix later.
        // PROB: Won't move DVD style and get stuck on south side if facing south when moving south.
        playPenScript.speed = 3.0f;
        playPenScript.enabled = true;

        switch(saveLoc)
        {
            case 0:
                fieldOne.Add(pet);
                pet.transform.position = new Vector3(-11, 0.2f, 10);
                playPenScript.fenceZone = zone1;
                saveLoc++;
                break;
            case 1:
                fieldTwo.Add(pet);
                pet.transform.position = new Vector3(11, 0.2f, 10);
                playPenScript.fenceZone = zone2;
                saveLoc++;
                break;
            case 2:
                fieldThree.Add(pet);
                pet.transform.position = new Vector3(-11, 0.2f, -10);
                playPenScript.fenceZone = zone3;
                saveLoc++;
                break;
            case 3:
                fieldFour.Add(pet);
                pet.transform.position = new Vector3(11, 0.2f, -10);
                playPenScript.fenceZone = zone4;
                saveLoc = 0;
                break;
        }

        totalSaved++;
    }
}
