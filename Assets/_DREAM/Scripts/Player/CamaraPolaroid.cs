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
    [SerializeField, Tooltip("El punto del centro de la pantalla. Se esconde mientras se apunta.")] private GameObject crosshair;
    [SerializeField] private PlayerMovement jugador;      // Si está desactivado no funciona la polaroid
    [SerializeField] private Inventario inventario;       // Si está solo se apunta con la cámara activa 
    [SerializeField] private Sprite icono;                // El icono de la cámara en el inventario
    [SerializeField] private Image flash;                 // Imagen blanca a pantalla completa del HUD
    [SerializeField] private float duracionFlash = 0.25f; // Segundos que tarda en desaparecer
    [SerializeField, Tooltip("Segundos que hay que esperar entre una foto y la siguiente")] private float recarga = 1f;
    [SerializeField, Tooltip("Marcado: Al andar se baja la cámara. Sin marcar: Apuntando no se puede andar")] private bool bajarAlMoverse = false;

    [Header("Foto")]
    [SerializeField, Tooltip("Ancho de la foto en píxeles")] private int anchoFoto = 676;
    [SerializeField, Tooltip("Alto de la foto en píxeles")] private int altoFoto = 638;
    [SerializeField, Tooltip("Alto en píxeles de la ventana transparente del visor")] private float altoVentanaVisor = 985f;
    [SerializeField, Tooltip("Donde se guardan las fotos. Sin álbum, la foto se hace pero no se guarda")] private Album album;
    [SerializeField, Tooltip("Metros a los que se puede fotografiar un objeto oculto")] private float distanciaFoto = 6f;

    private bool apuntando;
    private float flashRestante; // lo que le queda al flash
    private float recargaRestante; // Lo que falta para poder hacer otra foto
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
        bool andando = bajarAlMoverse && jugador.SeEstaMoviendo;
        bool quiereApuntar = clicDerecho && puede && !andando;

        // Apuntando, el clic izquierdo hace la foto si la cámara ya ha recargado
        if (apuntando && recargaRestante <= 0f && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) HacerFoto();
        Recargar();
        ApagarFlash();

        // Solo hacemos algo cuando cambia, no en cada frame
        if (quiereApuntar == apuntando) return;
        apuntando = quiereApuntar;

        visor.SetActive(apuntando);

        if (crosshair != null) crosshair.SetActive(!apuntando);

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
        RenderTexture foto = Fotografiar();

        if (album != null) album.MostrarVistaPrevia(foto);
        else Destroy(foto);

        if (flash != null) flashRestante = duracionFlash;
        recargaRestante = recarga;
        FotografiarObjeto();
    }

    // Si en el centro de la foto hay un objeto de la capa oculta, hace su On Interact
    private void FotografiarObjeto()
    {
        Transform ojo = camara.transform;
        if (!Physics.Raycast(ojo.position, ojo.forward, out RaycastHit golpe, distanciaFoto)) return;

        // Sin mirar la capa, al fotografiar una puerta también se abriría
        bool oculto = (capaOculta.value & (1 << golpe.collider.gameObject.layer)) != 0;
        if (oculto && golpe.collider.TryGetComponent(out Interactable objeto)) objeto.Interact();
    }

    // La cámara se dibuja una vez en una textura nueva
    private RenderTexture Fotografiar()
    {
        RenderTexture foto = new RenderTexture(anchoFoto, altoFoto, 24);
        float campoNormal = camara.fieldOfView;

        camara.fieldOfView = CampoDeLaVentana(campoNormal);
        camara.targetTexture = foto;
        camara.Render();

        camara.targetTexture = null;
        camara.fieldOfView = campoNormal;
        camara.ResetAspect(); // Vuelve a la proporción de la pantalla
        return foto;
    }

    // El campo de visión vertical que abarca la ventana del visor
    private float CampoDeLaVentana(float campo)
    {
        float fraccion = altoVentanaVisor / 1080f;
        float mitad = campo * 0.5f * Mathf.Deg2Rad;
        return 2f * Mathf.Atan(Mathf.Tan(mitad) * fraccion) * Mathf.Rad2Deg;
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

    // Cuenta atrás hasta que se puede volver a hacer una foto
    private void Recargar()
    {
        if (recargaRestante > 0f) recargaRestante -= Time.deltaTime;
    }
}
