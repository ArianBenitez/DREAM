using UnityEngine;

// Va en las herramientas que se cogen. Las mete en el inventario y solo desaparecen si han entrado.
public class Recoger : MonoBehaviour
{
    [SerializeField] private Inventario inventario; // El del HUD
    [SerializeField] private Sprite icono;          // Lo que se ve en el inventario

    // Se llama desde el On Interact de su interactable
    public void Coger()
    {
        if (inventario.Anadir(icono)) gameObject.SetActive(false);
        else Mensajes.Decir("No puedo llevar más");
    }
}
