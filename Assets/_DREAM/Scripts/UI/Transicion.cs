using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Va en un Canvas por encima de todo. La escena empieza en negro y se aclara. Al ir a otra, se oscurece antes de cargarla
public class Transicion : MonoBehaviour
{
    [Header("Fundido")]
    [SerializeField, Tooltip("La imagen negra que tapa toda la pantalla")] private Image telon;
    [SerializeField, Tooltip("Segundos que tarda en aclararse o en oscurecerse")] private float duracion = 1f;

    private string siguienteEscena; // La escena a la que se va. Null si no se va a ninguna
    private float opacidad = 1f;    // Lo que tapa el telón, de 0(nada) a 1(todo)
    
    private bool Saliendo => siguienteEscena != null;

    private void Awake()
    {
        Pintar();
    }

    // Oscurece la pantalla y carga la escena. Se llama desde un evento del Inspector, con el nombre de la escena
    public void CambioEscena(string escena)
    {
        if (Saliendo) return; // Si ya se está yendo a otra, no hace nada
        siguienteEscena = escena;
    }

    private void Update()
    {
        float objetivo = Saliendo ? 1f : 0f;
        if (opacidad == objetivo) return;

        // Cargar una escena da un frame muy largo. Con el máx  de 0.05 el fundido no se lo salta
        float tiempo = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
        opacidad = Mathf.MoveTowards(opacidad, objetivo, tiempo / duracion);
        Pintar();

        if (Saliendo && opacidad >= 1f) SceneManager.LoadScene(siguienteEscena);
    }

    // Mientras se ve, el telón también tapa los clics. Transparente del todo se apaga
    private void Pintar()
    {
        telon.color = new Color(0f, 0f, 0f, opacidad);
        telon.enabled = opacidad > 0f;
    }
}
