using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GeneradorEnemicEspecial : MonoBehaviour
{
    public GameObject _NauEnemicEspecialPrefab;
    public float _iniciDelay = 8f;
    public float _interval = 20f;
    public float _probabilitat = 0.5f;

    void Start()
    {
        InvokeRepeating(nameof(CreaEnemicEspecial), _iniciDelay, _interval);
    }

    public void AturaGenerarEnemicEspecial()
    {
        CancelInvoke(nameof(CreaEnemicEspecial));
    }

    private void CreaEnemicEspecial()
    {
        if (_NauEnemicEspecialPrefab == null)
        {
            return;
        }

        if (Random.value > _probabilitat)
        {
            return;
        }

        Vector2 minPantalla = Camera.main.ViewportToWorldPoint(new Vector2(0f, 0f));
        Vector2 maxPantalla = Camera.main.ViewportToWorldPoint(new Vector2(1f, 1f));

        float posicioHoritzontalComponentX = Random.Range(minPantalla.x, maxPantalla.x);
        Vector2 posicio = new Vector2(posicioHoritzontalComponentX, maxPantalla.y);

        Instantiate(_NauEnemicEspecialPrefab, posicio, Quaternion.identity);
    }
}
