using UnityEngine;
using UnityEngine.InputSystem;

// Va en la cámara del jugador. Con el clic derecho mantenido se apunta con la polaroid, 
// sale el marco del visor y la cámara dibuja también la capa oculta
public class CamaraPolaroid : MonoBehaviour
{
    [SerializeField] private Camera camara;
    [SerializeField] private LayerMask capaOculta;   // Lo que solo se ve por el visor
    [SerializeField] private GameObject visor;       // El marco del HUD
    [SerializeField] private PlayerMovement jugador; // Si está desactivado no funciona la polaroid
    [SerializeField] private Inventario inventario;  // Si está solo se apunta con la cámara activa 
    [SerializeField] private Sprite icono;           // El icono de la cámara en el inventario

    private bool apuntando;
    public bool Apuntando => apuntando; // Lo lee PlayerInteraction para no interactuar mientras se apunta

    private void Start()
    {
        // Al empezar, la cámara no dibuja la capa oculta
        camara.cullingMask &= ~capaOculta.value;
        visor.SetActive(false); 
    }

    private void Update()
    {
        bool clicDerecho = Mouse.current != null && Mouse.current.rightButton.isPressed;
        bool tieneCamara = inventario == null || inventario.Activa == icono; // Sin inventario funciona como en Mecanica_Polaroid
        bool puede = jugador.enabled && Cursor.lockState == CursorLockMode.Locked && tieneCamara;
        bool quiereApuntar = clicDerecho && puede;

        // Solo hacemos algo cuando cambia, no en cada frame
        if (quiereApuntar == apuntando) return;
        apuntando = quiereApuntar;

        visor.SetActive(apuntando);
        jugador.PuedeAndar = !apuntando;

        if (apuntando)
        {
            camara.cullingMask |= capaOculta.value; // añade la capa
        }
        else
        {
            camara.cullingMask &= ~capaOculta.value; // la quita
        }
    }
}
