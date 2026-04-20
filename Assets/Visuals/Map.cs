using UnityEngine;
using System.Collections.Generic;

public class Map : MonoBehaviour
{
    public Dictionary<string, GameObject> visualReferences = new Dictionary<string, GameObject>();

    private void Awake()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            visualReferences.Add(transform.GetChild(i).gameObject.GetComponent<Referencer>().refName, transform.GetChild(i).gameObject);
        }
    }

    private void Update()
    {
           
    }
}
