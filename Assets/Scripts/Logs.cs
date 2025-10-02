using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Logs : MonoBehaviour
{
    int compteur = 0;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Je fonctionne");
    }

    // Update is called once per frame
    void Update()
    {
        compteur++;
        //print(compteur);
    }
}
