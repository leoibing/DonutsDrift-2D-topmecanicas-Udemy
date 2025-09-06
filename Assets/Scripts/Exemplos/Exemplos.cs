using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exemplos : MonoBehaviour
{

    //VECTOR2.DOT
    //VECTOR2.NORMALIZE
    //VECTOR2.NORMALIZED

    private Vector2 v1,v2; 

    // Start is called before the first frame update
    void Start()
    {

        v1 = new Vector2(2,67);
        v2 = new Vector2(3,95);

        //print(Vector2.Dot(v1.normalized,v2.normalized));

        //print(Vector2.Lerp(v1,v2,0.8f));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
