using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateOnClick : MonoBehaviour
{
    
    public GameObject aCopier;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

	void OnFire(){
		GameObject projectile = Instantiate(aCopier);
		projectile.transform.position = Camera.main.transform.position + Camera.main.transform.forward * 2.0f;
		Rigidbody rb = projectile.GetComponent<Rigidbody>();
		if(rb != null){
			rb.AddForce(Camera.main.transform.forward * 1500f);
		}

	}
}
