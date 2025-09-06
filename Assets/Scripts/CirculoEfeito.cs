using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CirculoEfeito : MonoBehaviour
{

    public Transform alvo;
    public CirculoGerenciador script;
    public Carro scriptCar;

    public Transform carro;
    public Image circuloEfeito;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(!script.gatilho)
        {
            Rotacao();

            if(circuloEfeito.fillAmount > 0 && circuloEfeito.fillAmount != 1)
            {
                circuloEfeito.fillAmount += 0.5f * Time.deltaTime;

            }
        }
        else
        {            
            Efeito360();
        }
        
    }

    void Rotacao()
    {
        if(alvo == null)
        {
            return;
        }
        else
        {
            Vector3 dir = alvo.transform.position - transform.position;
            float angulo = Mathf.Atan2(dir.y,dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0,0,angulo);
            
        }
    }

    void Efeito360()
    {
            if(scriptCar.relativeForce.x > 1)
            {
                circuloEfeito.fillClockwise = false;
            }
            else if(scriptCar.relativeForce.x < 0)
            {
                circuloEfeito.fillClockwise = true;
            }
		circuloEfeito.fillAmount -= 0.0089f * Mathf.Abs(carro.InverseTransformDirection(scriptCar.rb.velocity.normalized).x);
	}
}
