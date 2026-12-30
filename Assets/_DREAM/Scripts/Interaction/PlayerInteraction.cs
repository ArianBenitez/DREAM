using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using Unity.VisualScripting;

// Va en la cámara del jugador. Mira qué objeto tiene delante, enseña el texto "Pulsa Clic Izquierdo para..." y,
// le dice a ese objeto que ejecute lo que tiene en On Interact
public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private float interactionDistance = 2f; // Longitud del rayo de interacción
    [SerializeField] private TMP_Text interactionPrompt;     // El aviso del HUD
    [SerializeField] private ItemCard itemCard;              // La ficha 2D
    [SerializeField] private PlayerMovement playerMovement;  // Cuando abres la ficha de algún objeto se desactiva el movimiento
    [SerializeField] private LayerMask capasRayo = Physics.DefaultRaycastLayers; // Capas que ve el rayo. Se quita la del jugador 
                                                                                 // para que no choque con su propia cápusla
    [SerializeField] private CamaraPolaroid polaroid;        // Mientras se apunta no se interactúa

    private Interactable currentInteractable;  // lo que miras en el fotograma actual
    private Interactable previousInteractable; // lo que mirabas en el anterior fotograma, para no volver a pintar el aviso

    // LateUpdate va después de los Update, así el rayo sale de la cámara cuando ésta ya se ha movido en el fotograma actual
    private void LateUpdate()
    {
        // Con la ficha abierta el juego se detiene y solo escuchamos para cerrarla
        if (itemCard != null && itemCard.IsOpen)
        {
            currentInteractable = null;
            UpdatePrompt();

            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                CloseCard();
            }
            return;
        } 

        // Apuntando con la polaroid el clic izquierdo es para hacer la foto, no para interactuar
        if (polaroid != null && polaroid.Apuntando)
        {
            currentInteractable = null;
            UpdatePrompt();
            return;
        }

        currentInteractable = FindInteractable();
        UpdatePrompt();
        
        if (currentInteractable == null) return;

        // Solo con el ratón bloqueado, para no interactuar al pulsar fuera del juego en el editor
        if (Cursor.lockState == CursorLockMode.Locked && Keyboard.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            currentInteractable.Interact(); // Ejecuta su On Interact

            // Solo las notas, el manual y similares tienen imagen. 
            if (currentInteractable.CardImage != null)
            {
                OpenCard(currentInteractable);
            }
        }
    }

    private void OpenCard(Interactable item)
    {
        if (itemCard == null) return;

        itemCard.Show(item.CardImage);

        if (playerMovement != null)
        {
            playerMovement.enabled = false; // Deja de leer las teclas y el raton
        }
    }

    private void CloseCard()
    {
        itemCard.Hide();

        if (playerMovement != null)
        {
            playerMovement.enabled = true;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Lanza un rayo desde la cámara hacia delante y devuelve el primer objeto con el componente Interactable con el que choca
    private Interactable FindInteractable()
    {
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, interactionDistance, capasRayo, QueryTriggerInteraction.Ignore))
        {
            // Solo nos interesan los objetos interactuables que siguen activos
            if (hit.collider.TryGetComponent(out Interactable interactable) && interactable.enabled)
            {
                return interactable;
            }
        }
        return null;
    }

    private void UpdatePrompt()
    {
        if (interactionPrompt == null) return;

        // Si el personaje sigue mirando lo mismo que el frame anterior, no hay nada que hacer
        if (currentInteractable == previousInteractable) return;

        previousInteractable = currentInteractable;

        bool show = currentInteractable != null;
        Puntero.Resaltar(show);

        if (show)
        {
            interactionPrompt.text = "Pulsa Clic Izquierdo para " + currentInteractable.Frase;
        }
        interactionPrompt.gameObject.SetActive(show);
    }

    // Unity la llama al desactivar el componente. Quita el aviso y olvida lo último que se miraba para repintarlo al volver.
    private void OnDisable()
    {
        previousInteractable = null;
        Puntero.Resaltar(false);
        if (interactionPrompt != null) interactionPrompt.gameObject.SetActive(false);
    }
}
