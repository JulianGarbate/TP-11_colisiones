using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class interColisiones : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
       
    }


    // Update is called once per frame
    void Update()
    {
       
    }


    void OnCollisionEnter(Collision col)
    {
    Debug.Log("Hubo una colision con " + col.contacts[0].point + " con el objeto " + col.gameObject.name);  
    Destroy(col.gameObject, 3f);
    }
}


