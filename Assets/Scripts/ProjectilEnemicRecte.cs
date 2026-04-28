using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ProjectilEnemicRecte : MonoBehaviour
{
    public float _vel = 6f;
    private Vector2 _direccio = Vector2.down;

    void Update()
    {
        Vector2 novaPos = transform.position;
        novaPos += _direccio.normalized * _vel * Time.deltaTime;
        transform.position = novaPos;

        Vector2 minPantalla = Camera.main.ViewportToWorldPoint(new Vector2(0f, 0f));
        Vector2 maxPantalla = Camera.main.ViewportToWorldPoint(new Vector2(1f, 1f));

        if (novaPos.y < minPantalla.y || novaPos.x < minPantalla.x || novaPos.x > maxPantalla.x)
        {
            Destroy(gameObject);
        }
    }

    public void InicialitzaDireccio(Vector2 direccio)
    {
        _direccio = direccio.normalized;
    }

    private void OnTriggerEnter2D(Collider2D objecteTocat)
    {
        if (objecteTocat.tag == "NauJugador")
        {
            ValorsGlobals.vides -= 1;
            Destroy(gameObject);

            if (ValorsGlobals.vides <= 0)
            {
                SceneManager.LoadScene("EscenaResultats");
            }
        }
    }
}
