using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Gamemanager : MonoBehaviour
{
    public static Gamemanager inst;

    public bool gameOver = false;
    public GameObject menuGO;

    void Awake()
    {
        if(inst == null)
        {
            inst = this;
        }
        else if(inst != this)
        {
            Destroy(gameObject);
        }
    }

    public void JogarDenovo()
    {
        SceneManager.LoadScene(1);
        menuGO.SetActive(false);
    }
}
