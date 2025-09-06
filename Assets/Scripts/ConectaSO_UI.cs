using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConectaSO_UI : MonoBehaviour
{

    [SerializeField]
    private Image barraComb;
    [SerializeField]
    private SO_Combustivel sObjectComb;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        barraComb.fillAmount = sObjectComb.combustivelCarro/100;
    }
}
