using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Carro : MonoBehaviour
{

    [Header("Rigid Body")]
    public Rigidbody2D rb;
    
    [Header("Velocidade e Alvo")]
    [SerializeField] private float maxSpeed,acceleration,target,currentSpeed;
    
    [SerializeField]private Vector2 speed;

    [Header("Variaveis diversas")]
    public float hori;
    private float aux;
    private float driftForce;
    public Vector2 relativeForce;
    [SerializeField]private Transform rd,re;

    [Header("Lista de Marcas")]
    [SerializeField]private List<GameObject> marcas = new List<GameObject>();
    
    [Header("Combustivel")]
    public float combustivel;

    [Header("ScriptableObject")]
    [SerializeField]private SO_Combustivel scriptObj;

    


    void AddMarcas()
    {
        GameObject marcaRD = GameObject.Instantiate(Resources.Load("Marcas")) as GameObject;
        GameObject marcaRE = GameObject.Instantiate(Resources.Load("Marcas")) as GameObject;

        marcaRD.transform.position = rd.position;
        marcaRD.transform.rotation = rd.rotation;
        marcaRE.transform.position = re.position;
        marcaRE.transform.rotation = re.rotation;

        marcas.Add(marcaRD);
        marcas.Add(marcaRE);


    }

    

    // Start is called before the first frame update
    void Start()
    {
        combustivel = 100;
        scriptObj.combustivelCarro = combustivel;


    }

    void Update()
    {

    }


    void FixedUpdate()
    {
        if(!Gamemanager.inst.gameOver)
        {

            
            if(combustivel <= 0)
            {
                rb.velocity = rb.velocity * 0.95f;
                GameOverMetodo();
            }
            else
            {
                hori = -Input.GetAxis("Horizontal");

                speed = transform.up * acceleration;
                rb.AddForce(speed);


                aux = Vector2.Dot(rb.velocity, rb.GetRelativeVector(Vector2.up));

                if(aux >= 0.0f)
                {
                    rb.rotation += hori * target * (rb.velocity.magnitude/maxSpeed * 0.8f);
                }
                else
                {
                    rb.rotation -= hori * target * (rb.velocity.magnitude/maxSpeed * 0.8f);
                }

                driftForce = Vector2.Dot(rb.velocity, rb.GetRelativeVector(Vector2.left)) * 2.0f;
                relativeForce = Vector2.right * driftForce;
                rb.AddForce(rb.GetRelativeVector(relativeForce));
                
                if(rb.velocity.magnitude > maxSpeed)
                {
                    rb.velocity = rb.velocity.normalized * maxSpeed;
                }

                currentSpeed = rb.velocity.magnitude;

                if(combustivel > 0)
                {
                    combustivel -= Time.deltaTime * 10; 
                    scriptObj.combustivelCarro = combustivel;
                }

                if(combustivel < 0)
                {
                    combustivel = 0;
                    scriptObj.combustivelCarro = combustivel;
                }            

                

                if(rb.velocity.magnitude <= 4.9f)
                {
                    AddMarcas();
                }
            }
        }
        else
        {
            rb.velocity = rb.velocity * 0.95f;
        }

    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if(col.gameObject.CompareTag("Comb"))
        {
            combustivel += 10;
            Destroy(col.gameObject);
        }

        if(col.gameObject.CompareTag("GameOver"))
        {
            GameOverMetodo();
        }
    }

    void GameOverMetodo()
    {
        Gamemanager.inst.gameOver = true;
        Gamemanager.inst.menuGO.SetActive(true);
    }

	public void Direcao(int dir)
	{
		hori = dir;
	}
    



}
