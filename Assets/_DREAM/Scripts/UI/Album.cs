using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

// Va en el HUD. Guarda las fotos de la polaroid en sus huecos. Con TAB se abre y se cierra
public class Album : MonoBehaviour
{
    [Header("Álbum")]
    [SerializeField, Tooltip("El panel del álbum. Empieza apagado")] private GameObject panelAlbum;
    [SerializeField, Tooltip("Las imágenes donde se ve cada foto, en orden")] private RawImage[] fotosGuardadas;
    [SerializeField, Tooltip("El texto que indica que el álbum está lleno")] private GameObject avisoAlbumLleno;
    [SerializeField, Tooltip("Se esconde mientras hay una foto ampliada, para que no se vea debajo de la suya")] private GameObject leyendaAlbum;

    [Header("Vista previa")]
    [SerializeField, Tooltip("El panel que sale al hacer una foto para guardarla o descartarla")] private GameObject panelVistaPrevia;
    [SerializeField, Tooltip("La imagen de la foto en la vista previa")] private RawImage fotoPrevia;

    [Header("Foto ampliada")]
    [SerializeField, Tooltip("El panel que enseña una foto del álbum en grande, con la papelera y la X")] private GameObject panelFotoAmpliada;
    [SerializeField, Tooltip("La imagen de la foto ampliada")] private RawImage fotoAmpliada;
    [SerializeField, Tooltip("La confirmación de si de verdad quieres descartar la foto")] private GameObject panelPreguntaTirar;

    [Header("Jugador")]
    [SerializeField, Tooltip("Se apaga mientras el álbum está abierto")] private PlayerMovement movimientoJugador;
    [SerializeField, Tooltip("Se apaga mientras el álbum está abierto")] private PlayerInteraction interaccionJugador;

    [Header("Desbloqueo")]
    [SerializeField, Tooltip("Marcado: el álbum no se abre hasta que se llame a Desbloquear, al coger la Polaroid")] private bool bloqueadoAlEmpezar;

    private Texture fotoPendiente; // La foto nueva que todavía no está en ningún hueco
    private int huecoAmpliado = -1; // El hueco cuya foto se ve ampliada (-1 = ninguno)
    
    private bool bloqueado; // Mientras sea true, TAB no abre el álbum

    private bool AlbumAbierto => panelAlbum.activeSelf;

    private bool PuedeAbrirse => movimientoJugador.enabled && !bloqueado; // El álbum no puede abrirse ni con otra interfaz abierta ni antes de tener la cámara

    private void Start()
    {
        panelAlbum.SetActive(false);
        avisoAlbumLleno.SetActive(false);
        foreach (RawImage foto in fotosGuardadas) foto.gameObject.SetActive(false); // Los huecos vacíos no enseñan nada
        panelVistaPrevia.SetActive(false);
        panelFotoAmpliada.SetActive(false);
        panelPreguntaTirar.SetActive(false);
        bloqueado = bloqueadoAlEmpezar;
    }

    private void LateUpdate()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            if (AlbumAbierto) CerrarAlbum();
            else if (PuedeAbrirse) AbrirAlbum(); // Solo si no hay otra interfaz abierta
        }
        else if (AlbumAbierto && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (panelPreguntaTirar.activeSelf) CancelarTirar();
            else if (panelFotoAmpliada.activeSelf) CerrarFotoAmpliada();
            else CerrarAlbum();
        }
    }

    // La llama la polaroid al hacer una foto
    public void MostrarVistaPrevia(Texture foto)
    {
        fotoPendiente = foto;
        fotoPrevia.texture = foto;
        panelVistaPrevia.SetActive(true);
        PararJuego();
    }

    // La llama la Polaroid al cogerla. Cámara y álbum van juntos
    public void Desbloquear()
    {
        bloqueado = false;
    }

    // Botón Guardar de la vista previa
    public void GuardarFoto()
    {
        panelVistaPrevia.SetActive(false);

        RawImage huecoLibre = BuscarHuecoLibre();
        if (huecoLibre != null)
        {
            ColocarFotoPendiente(huecoLibre);
            ReanudarJuego();
            Mensajes.Decir("Foto guardada en el álbum");
        }
        else
        {
            AvisarAlbumLleno();
        }
    }

    // Botón Descartar de la vista previa
    public void DescartarFoto()
    {
        panelVistaPrevia.SetActive(false);
        DescartarFotoPendiente();
        ReanudarJuego();
    }

    // La llama el botón de cada hueco, con un número empezando por 0
    public void AmpliarFoto(int numero)
    {
        if (fotosGuardadas[numero].texture == null) return; // Un hueco vacío no tiene nada que ampliar

        huecoAmpliado = numero;
        fotoAmpliada.texture = fotosGuardadas[numero].texture;
        panelFotoAmpliada.SetActive(true);
        leyendaAlbum.SetActive(false);
    }

    // Botón X de la vista en grande
    public void CerrarFotoAmpliada()
    {
        panelPreguntaTirar.SetActive(false);
        panelFotoAmpliada.SetActive(false);
        huecoAmpliado = -1;
        leyendaAlbum.SetActive(true);
    }
    
    // Botón papelera de la foto ampliada. Confirmación antes de descartar la foto.
    public void PreguntarTirar()
    {
        panelPreguntaTirar.SetActive(true);
    }

    // Botón Cancelar de la pregunta
    public void CancelarTirar()
    {
        panelPreguntaTirar.SetActive(false);
    }

    // Botón Sí de la confirmación. Con el álbum lleno, la foto nueva ocupa el hueco que queda libre
    public void TirarFoto()
    {
        RawImage hueco = fotosGuardadas[huecoAmpliado];
        VaciarHueco(hueco);
        if (fotoPendiente != null) ColocarFotoPendiente(hueco);
        CerrarFotoAmpliada();
    }

    public void CerrarAlbum()
    {
        CerrarFotoAmpliada();
        DescartarFotoPendiente(); // Si se cierra sin elegir, la foto nueva se descarta
        avisoAlbumLleno.SetActive(false);
        panelAlbum.SetActive(false);
        ReanudarJuego();
    }

    private void AbrirAlbum()
    {
        panelAlbum.SetActive(true);
        PararJuego();
    }

    // Con el álbum lleno se abre para que descartes una foto y hagas sitio
    private void AvisarAlbumLleno()
    {
        avisoAlbumLleno.SetActive(true);
        AbrirAlbum();
    }

    private RawImage BuscarHuecoLibre()
    {
        foreach (RawImage foto in fotosGuardadas)
        {
            if (foto.texture == null) return foto;
        }
        return null; // Álbum lleno
    }

    // Enciende la foto con su marco
    private void ColocarEnHueco(RawImage hueco, Texture foto)
    {
        hueco.texture = foto;
        hueco.gameObject.SetActive(true);
    }

    // Mete en el hueco la foto que estaba esperando y quita el aviso de álbum lleno
    private void ColocarFotoPendiente(RawImage hueco)
    {
        ColocarEnHueco(hueco, fotoPendiente);
        fotoPendiente = null;
        avisoAlbumLleno.SetActive(false);
    }

    // Borra la foto de la memoria y deja el hueco vacío
    private void VaciarHueco(RawImage hueco)
    {
        Destroy(hueco.texture);
        hueco.texture = null;
        hueco.gameObject.SetActive(false);
    }

    private void DescartarFotoPendiente()
    {
        if (fotoPendiente == null) return;
        Destroy(fotoPendiente);
        fotoPendiente = null;
    }

    // Con el álbum abierto se bloquea el movimiento y se activa el cursor
    private void PararJuego()
    {
        movimientoJugador.enabled = false;
        interaccionJugador.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Hace lo contrario de PararJuego()
    private void ReanudarJuego()
    {
        movimientoJugador.enabled = true;
        interaccionJugador.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Al salir de la escena, las fotos se borran de la memoria de la tarjeta gráfica. Unity no lo hace solo con las RenderTexture
    private void OnDestroy()
    {
        foreach (RawImage foto in fotosGuardadas)
        {
            if (foto.texture != null) Destroy(foto.texture);
        }
        DescartarFotoPendiente();
    }
}
