using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CriacaoCirculos : MonoBehaviour
{
   
    
    public Vector2 centro;

    public float raio;

    
    
     public float numObjects = 0.7f;
     public GameObject prefab;


    // Start is called before the first frame update
    void Start()
    {
        centro = transform.position;
        InstantiateCircle () ;
     }

    // Update is called once per frame
    void Update()
    {
        
    }

    void InstantiateCircle () 
    {
     
     for (float i = 0; i < Mathf.PI * 2; i+=numObjects)
     {
         float x = centro.x + raio * Mathf.Cos(i);
         float y = centro.y + raio * Mathf.Sin(i);         
         Instantiate(prefab, new Vector2(x,y), Quaternion.identity);
     }
    }

    public void AjustaValorEditor(float val)
    {
        numObjects = val;
    }
}
