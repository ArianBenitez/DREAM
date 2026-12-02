using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


// Va en la cámara del jugador. Con el clic derecho mantenido se apunta con la polaroid, 
// sale el marco del visor y la cámara dibuja también la capa oculta
public class CamaraPolaroid : MonoBehaviour
{
    [SerializeField] private Camera camara;
    [SerializeField] private LayerMask capaOculta;        // Lo que solo se ve por el visor
    [SerializeField] private GameObject visor;            // El marco del HUD
    [SerializeField] private PlayerMovement jugador;      // Si está desactivado no funciona la polaroid
    [SerializeField] private Inventario inventario;       // Si está solo se apunta con la cámara activa 
    [SerializeField] private Sprite icono;                // El icono de la cámara en el inventario
    [SerializeField] private Image flash;                 // Imagen blanca a pantalla completa del HUD
    [SerializeField] private float duracionFlash = 0.25f; // Segundos que tarda en desaparecer
    [SerializeField] private int tamanoFoto = 512;        // La imagen es cuadrada de 512x512
    [SerializeField, Tooltip("Donde se guardan las fotos. Sin álbum, la foto se hace pero no se guarda")] private Album album;

    private bool apuntando;
    private float flashRestante; // lo que le queda al flash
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

        // Apuntando, el clic izquierdo hace la foto
        if (apuntando && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) HacerFoto();
        ApagarFlash();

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

    private void HacerFoto()
    {
        // La polaroid se dibuja una vez en una textura nueva. Como estamos apuntando, sale también la capa oculta.
        RenderTexture foto = new RenderTexture(tamanoFoto, tamanoFoto, 24);
        camara.targetTexture = foto;
        camara.Render();
        camara.targetTexture = null;
        camara.ResetAspect(); // Vuelve a la proporción de la pantalla después de la foto cuadrada

        if (album != null) album.Guardar(foto);
        else Destroy(foto);

        if (flash != null) flashRestante = duracionFlash;
    }

    // Baja la opacidad del flash hasta que desaparece
    private void ApagarFlash()
    {
        if (flash == null || flashRestante <= 0f) return;

        flashRestante -= Time.deltaTime;
        Color color = flash.color;
        color.a = Mathf.Max(flashRestante / duracionFlash, 0f);
        flash.color = color;
    }
}
