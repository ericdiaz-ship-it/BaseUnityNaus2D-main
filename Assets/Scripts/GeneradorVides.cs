using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GeneradorVides : MonoBehaviour
{

    public GameObject _NauEnemicPrefab;

    // Start is called before the first frame update
    void Start()
    {
        IniciGeneraVides();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void IniciGeneraVides()
    {
        // Param1: Nom mètode a cridar.
        // Param2: temps fins a cridar-se.
        // Param3: temps entre repeticions
        InvokeRepeating("CreaVida", 8f, 8f);
    }

    public void AturaGenerarVides()
    {
        CancelInvoke("CreaVida");
    }

    private void CreaVida()
    {
        if (Random.value > 0.4f)
        {
            return;
        }

        GameObject vida = Instantiate(_NauEnemicPrefab);

        // Anem a situar en una posici� aleat�ria (per� a dalt) l'enemic creat.

        Vector2 minPantalla = Camera.main.ViewportToWorldPoint(new Vector2(0f, 0f));
        Vector2 maxPantalla = Camera.main.ViewportToWorldPoint(new Vector2(1f, 1f));

        // Trobem posici� x aleatoria entre el marge esquerra i dret de la pantalla.
        float posicioHoritzontalComponentX = Random.Range(minPantalla.x, maxPantalla.x);

        vida.transform.position = new Vector2(posicioHoritzontalComponentX, maxPantalla.y);
    }
}
