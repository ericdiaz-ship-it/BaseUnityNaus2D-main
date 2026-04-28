using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NauEnemicEspecial : MonoBehaviour
{
    public GameObject _ExplosioPrefab;
    public GameObject _ProjectilEnemicPrefab;
    public float _velHoritzontal = 2.5f;
    public float _velVertical = 3f;
    public float _tempsEntreDispars = 0.5f;

    private Vector2 _direccio;
    private bool _moureHoritzontal = true;
    private float _minX;
    private float _maxX;
    private float _minY;

    void Start()
    {
        Vector2 minPantalla = Camera.main.ViewportToWorldPoint(new Vector2(0f, 0f));
        Vector2 maxPantalla = Camera.main.ViewportToWorldPoint(new Vector2(1f, 1f));

        _minX = minPantalla.x;
        _maxX = maxPantalla.x;
        _minY = minPantalla.y;

        float centreX = (minPantalla.x + maxPantalla.x) * 0.5f;
        if (transform.position.x >= centreX)
        {
            _direccio = Vector2.left;
        }
        else
        {
            _direccio = Vector2.right;
        }

        InvokeRepeating(nameof(DisparaBaixa), 0.1f, _tempsEntreDispars);
    }

    void Update()
    {
        Vector2 novaPos = transform.position;

        if (_moureHoritzontal)
        {
            novaPos += _direccio * _velHoritzontal * Time.deltaTime;

            if (novaPos.x <= _minX || novaPos.x >= _maxX)
            {
                _moureHoritzontal = false;
            }
        }
        else
        {
            novaPos += Vector2.down * _velVertical * Time.deltaTime;
        }

        transform.position = novaPos;

        if (novaPos.y < _minY)
        {
            Destroy(gameObject);
        }
    }

    private void DisparaBaixa()
    {
        if (_ProjectilEnemicPrefab == null)
        {
            return;
        }

        GameObject projectil = Instantiate(_ProjectilEnemicPrefab);
        projectil.transform.position = transform.position;

        ProjectilEnemicRecte projectilRecte = projectil.GetComponent<ProjectilEnemicRecte>();
        if (projectilRecte != null)
        {
            projectilRecte.InicialitzaDireccio(Vector2.down);
        }
    }

    private void OnTriggerEnter2D(Collider2D objecteTocat)
    {
        if (objecteTocat.CompareTag("ProjectilJugador"))
        {
            GameObject explosio = Instantiate(_ExplosioPrefab);
            explosio.transform.position = transform.position;

            int puntsEnemic = 500;
            GameObject.Find("TextPunts").GetComponent<TextPuntsJugador>().setPuntsJugador(puntsEnemic);

            Destroy(objecteTocat.gameObject);
            Destroy(gameObject);
        }
        else if (objecteTocat.CompareTag("NauJugador"))
        {
            GameObject explosio = Instantiate(_ExplosioPrefab);
            explosio.transform.position = transform.position;

            ValorsGlobals.vides -= 1;
            Destroy(gameObject);

            if (ValorsGlobals.vides <= 0)
            {
                SceneManager.LoadScene("EscenaResultats");
            }
        }
    }
}
