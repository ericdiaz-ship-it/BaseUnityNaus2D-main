using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PantallaResultats : MonoBehaviour
{
    [SerializeField]
    private TMPro.TextMeshProUGUI puntsAconseguits;
    [SerializeField]
    private TMPro.TextMeshProUGUI videsAgafades;

    // Start is called before the first frame update
    void Start()
    {
        puntsAconseguits.text = ValorsGlobals.puntsAconseguits;
        videsAgafades.text = "Vides agafades: " + ValorsGlobals.videsAgafades;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
     public void AnarAInci()
    {
        ValorsGlobals.puntsAconseguits = "Punts: 0";
        ValorsGlobals.videsAgafades = 0;
        ValorsGlobals.vides = 3;
        SceneManager.LoadScene("EscenaInici");
    }
}
