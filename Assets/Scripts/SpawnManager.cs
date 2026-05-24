using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    // empty array of animals
    public GameObject[] animalPrefabs;
    private float spawnRangeX = 28.0f;
    private float startDelay = 2.0f;
    private float spawnInterval = 1.5f;
    public GameManager gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        InvokeRepeating("SpawnRandomAnimal", startDelay, spawnInterval) ;
    }

    // Update is called once per frame
    void Update()
    {

    }

    void SpawnRandomAnimal()
    {

        if(gameManager.IsGameOver())
        {
            return;
        }

        int animalIndex = Random.Range(0, animalPrefabs.Length);

        // test code to spawn
        //Vector3 spawnPos = new Vector3(0, 0, spawnPosZ);
        //Instantiate(animalPrefabs[animalIndex], spawnPos, animalPrefabs[animalIndex].transform.rotation);

        // assign a spawn pos
        int spawnFrom = Random.Range(0, 4); //0n, 1s, 2e, 3w
        Vector3 spawnPos = Vector3.zero;
        Quaternion spawnRot = Quaternion.identity;

        switch(spawnFrom)
        {
            // north
            case 0:
                spawnPos = new Vector3(0, 0, 20.0f);

                // face south
                spawnRot = Quaternion.Euler(0, 180, 0);
                break;

            // south
            case 1:
                spawnPos = new Vector3(0, 0, -17.0f);

                // north
                spawnRot = Quaternion.Euler(0, 0, 0);
                break;

            // east
            case 2:
                spawnPos = new Vector3(spawnRangeX, 0, 0);

                // west
                spawnRot = Quaternion.Euler(0, -90, 0);
                break;

            // west
            case 3:
                spawnPos = new Vector3(-spawnRangeX, 0, 0);

                // east
                spawnRot = Quaternion.Euler(0, 90, 0);
                break;
        }

        Instantiate(animalPrefabs[animalIndex], spawnPos, spawnRot);

    }
}