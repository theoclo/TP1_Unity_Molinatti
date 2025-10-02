using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateCube : MonoBehaviour
{
    [SerializeField] private float rotationAngle = 3.0f;

    private bool rAppuye = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (rAppuye)
        {
            transform.Rotate(0, rotationAngle, 0);
        }
    }

    private void OnRotate()
    {
        rAppuye = !rAppuye;
        Debug.Log("R appuyé");
        
    }
}
