using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextVidesJugador : MonoBehaviour
{
    private TMPro.TextMeshProUGUI _videsJugadorText;

    void Start()
    {
        _videsJugadorText = GetComponent<TMPro.TextMeshProUGUI>();
        ActualitzarVides();
    }

    void Update()
    {
        ActualitzarVides();
    }

    public void ActualitzarVides()
    {
        _videsJugadorText.text = "Vides: " + ValorsGlobals.vides;
    }

    public void InicialitzarVides()
    {
        ValorsGlobals.vides = 3;
        ActualitzarVides();
    }
}
