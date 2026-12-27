using UnityEngine;
using UnityEngine.Events;

// Va en las herramientas que se cogen. Las mete en el inventario y solo desaparecen si han entrado.
public class Recoger : MonoBehaviour
{
    [SerializeField] private Inventario inventario; // El del HUD
    [SerializeField] private Sprite icono;          // Lo que se ve en el inventario
    [SerializeField, Tooltip("Se le avisa solo si la herramienta ha entrado en el inventario")] private UnityEvent alCoger;

    // Se llama desde el On Interact de su interactable
    public void Coger()
    {
        if (inventario.Anadir(icono))
        {
            Guardada();
        }
        else Mensajes.Decir("No puedo llevar más");
    }

    // Si ya está en el inventario, desaparece de la escena y avisa
    private void Guardada()
    {
        gameObject.SetActive(false);
        alCoger.Invoke();
    }
}
