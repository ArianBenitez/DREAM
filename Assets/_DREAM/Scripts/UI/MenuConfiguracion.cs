using UnityEngine;
using UnityEngine.Events;

// Va en Panel_Configuracion. La libreta de configuración, con una página por apartado. La abre el menú en el que esté
public class MenuConfiguracion : MonoBehaviour
{
    [Header("Páginas")]
    [SerializeField, Tooltip("La página con los apartados. Es la que sale al abrir la libreta")] private GameObject panelPortada;
    [SerializeField, Tooltip("Todas las páginas, también la portada. Solo se ve una a la vez")] private GameObject[] paginas;

    [Header("Al cerrar")]
    [SerializeField, Tooltip("Lo que pasa al cerrar la libreta. En la pausa, que vuelve a salir el menú")] private UnityEvent alCerrar;

    public bool Abierta => gameObject.activeSelf; // Lo lee el menú para saber si ESC es para la libreta

    // Siempre se abre por la portada
    public void Abrir()
    {
        gameObject.SetActive(true);
        MostrarPagina(panelPortada);
    }

    // Botón Salir de la portada
    public void Cerrar()
    {
        gameObject.SetActive(false);
        alCerrar.Invoke();
    }

    // La llaman los botones de los apartados, las flechas y el de volver, cada uno con su página
    public void MostrarPagina(GameObject pagina)
    {
        foreach (GameObject otra in paginas) otra.SetActive(otra == pagina);
    }

    // Un paso atrás con ESC vuelve a la portada o, si ya se está en ella, cierra la libreta
    public void Atras()
    {
        if (panelPortada.activeSelf) Cerrar();
        else MostrarPagina(panelPortada);
    }
}
