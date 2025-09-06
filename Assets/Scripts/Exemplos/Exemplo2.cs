using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exemplo2 : MonoBehaviour
{

    //INTERPOLACAO LINEAR
    /*
        |2 |3 | H
        |67|95| L

        2,8 = 89,4

        p(X = 2, Y = 67) E P(3, 95)

        p(X) = AX + B

        67 = A.2 + B (-1)
        95 = A.3 + B

        A = 28 
        67 = 28.2 + B -- B = 11

        P(X) = 28.X + 11 -- 89,4

        2,8 H
        89,4 L
    
     */

     private Vector2 v1,v2;


    // Start is called before the first frame update
    void Start()
    {
        v1 = new Vector2(2,67);
        v2 = new Vector2(3,95);

//        print(Vector2.Lerp(v1,v2,0.8f));

        //Vector2.SqrMagnitude
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
