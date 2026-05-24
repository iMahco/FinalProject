using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPooler : MonoBehaviour
{
    public static ObjectPooler SharedInstance;
    public List<GameObject> safeBulletObjects;
    public List<GameObject> dangerBulletObjects;
    public GameObject safePool;
    public GameObject dangerPool;
    public int amountToPool;

    void Awake()
    {
        SharedInstance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        // Loop through list of pooled objects,deactivating them and adding them to the list 
        safeBulletObjects = new List<GameObject>();
        dangerBulletObjects = new List<GameObject>();

        for (int i = 0; i < amountToPool; i++)
        {
            GameObject obj = (GameObject)Instantiate(safePool);
            GameObject objTwo = (GameObject)Instantiate(dangerPool);
            obj.SetActive(false);
            objTwo.SetActive(false);
            safeBulletObjects.Add(obj);
            dangerBulletObjects.Add(objTwo);
            obj.transform.SetParent(this.transform); // set as children of Spawn Manager
            objTwo.transform.SetParent(this.transform); // set as children of Spawn Manager
        }
    }

    public GameObject GetSavingBulletObject()
    {
        // For as many objects as are in the pooledObjects list
        for (int i = 0; i < safeBulletObjects.Count; i++)
        {
            // if the pooled objects is NOT active, return that object 
            if (!safeBulletObjects[i].activeInHierarchy)
            {
                return safeBulletObjects[i];
            }
        }
        // otherwise, return null   
        return null;
    }

    public GameObject GetDangerBulletObject()
    {
        // For as many objects as are in the pooledObjects list
        for (int i = 0; i < dangerBulletObjects.Count; i++)
        {
            // if the pooled objects is NOT active, return that object 
            if (!dangerBulletObjects[i].activeInHierarchy)
            {
                return dangerBulletObjects[i];
            }
        }
        // otherwise, return null   
        return null;
    }

}
