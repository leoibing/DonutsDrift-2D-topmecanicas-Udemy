using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exemplo3 : MonoBehaviour
{

    public Vector2 posInicial;
    public float x,y;
    public bool usaCos,usaSen;
    // Start is called before the first frame update
    void Start()
    {
        posInicial = transform.position;
    }

    // Update is called once per frame
    void Update()
    {

        x = posInicial.x;
        y = posInicial.y;

        if(usaSen)
        {
            y = Mathf.Sin(Time.time);            
        }
        if(usaCos)
        {
            x = Mathf.Cos(Time.time);
        }

        transform.position = new Vector2(x,y);
    }
}
