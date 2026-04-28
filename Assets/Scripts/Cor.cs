using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cor : MonoBehaviour
{
    float _vel = 2.5f;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Vector2 novaPos = transform.position;
        Vector2 direccio = new Vector2(0f, -1f);
        novaPos = novaPos + direccio * _vel * Time.deltaTime;
        transform.position = novaPos;

        Vector2 minPantalla = Camera.main.ViewportToWorldPoint(new Vector2(0, 0));
        if (transform.position.y < minPantalla.y)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D objecteTocat)
    {
        if (objecteTocat.tag == "NauJugador")
        {
            ValorsGlobals.vides += 1;
            ValorsGlobals.videsAgafades += 1;
            Destroy(gameObject);
        }
    }
}
