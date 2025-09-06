using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CirculoGerenciador : MonoBehaviour
{
    public bool gatilho; 


    void OnTriggerEnter2D(Collider2D col)
    {
        if(col.gameObject.CompareTag("carro"))
        {
            gatilho = true;
        }
    }

    void OnTriggerExit2D(Collider2D col)
    {
        if(col.gameObject.CompareTag("carro"))
        {
            gatilho = false;
        }
    }
}
