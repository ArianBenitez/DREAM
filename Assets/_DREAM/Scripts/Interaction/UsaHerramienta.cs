using UnityEngine;
using UnityEngine.Events;

// Va en los objetos que necesitan una herramienta concreta, activa en el inventario
public class UsaHerramienta : MonoBehaviour
{
    [SerializeField] private Inventario inventario; // El del HUD
    [SerializeField] private Sprite herramienta;    // El icono de la herramienta necesaria
    [SerializeField] private bool gastar;           // Si la herramienta desaparece del inventario al usarla
    [SerializeField] private bool repetir;          // Una vez usada, se puede volver a hacer sin la herramienta, 
                                                    // como una puerta ya abierta con llave
    [SerializeField] private string mensajeSinHerramienta = "No puedo hacer nada con esto"; // Lo que dice si no está activa
    [SerializeField] UnityEvent alUsar;             // Lo que pasa al usarla, se rellena en el Inspector

    private bool usado; // Solo funciona una vez
    // Se llama desde el On Interact de su Interactable
    public void Usar()
    {
        // Si un objeto ya ha sido usado y si se puede repetir, hace su acción de nuevo. Si no, no hace nada
        if (usado)
        {
            if (repetir) alUsar.Invoke();
            return;
        }

        // La herramienta se reconoce por su icono, que es lo que guarda el inventario
        if (herramienta == null || inventario.Activa != herramienta)
        {
            Mensajes.Decir(mensajeSinHerramienta);
            return;
        }
        usado = true;
        if (gastar) inventario.GastarActiva();
        alUsar.Invoke();
    }

}
