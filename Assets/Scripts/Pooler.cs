using System.Collections.Generic;
using UnityEngine;

public class Pooler : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private int poolSize = 10;//size of the pool
    private List<GameObject> pool;//list of pooled objects

    private void Start()
    {
        //new pooler
        pool = new List<GameObject>();
        for (int i = 0; i < poolSize; i++)
        {
            CreateNewObject();
        }
    }
    public GameObject CreateNewObject()
    {
        GameObject obj = Instantiate(prefab, transform);//create new object
        obj.SetActive(false);//deactivate object
        pool.Add(obj);//add object to pool list
        return obj;
    }
    public GameObject GetPooledObject()
    {
        foreach (GameObject obj in pool)
        {
            if (!obj.activeSelf)//if object is not active
            {
                return obj;//return object
            }
        }
        return CreateNewObject();//if no object is available, create new object
    }
}
