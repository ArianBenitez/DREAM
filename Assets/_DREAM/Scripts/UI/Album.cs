using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using Unity.VisualScripting;

// Va en el HUD. Guarda las fotos de la polaroid en sus huecos. Con TAB se abre y se cierra
public class Album : MonoBehaviour
{
    [Header("Interfaz")]
    [SerializeField, Tooltip("El panel del álbum. Empieza apagado")] private GameObject panel;
    [SerializeField, Tooltip("Las imágenes donde se ve cada foto, en orden")] private RawImage[] huecos;
    [SerializeField, Tooltip("El texto que indica que has llegado al límite de imágenes")] private GameObject aviso;
    [SerializeField, Tooltip("El panel de la vista previa para decidir si se descarta o se guarda")] private GameObject vistaPrevia;
    [SerializeField, Tooltip("La imagen de la vista previa")] private RawImage fotoPrevia;

    [Header("Vista en grande")]
    [SerializeField, Tooltip("El panel que enseña una foto del álbum en grande, con la papelera y la X")] private GameObject vistaGrande;
    [SerializeField, Tooltip("La imagen de la foto en grande")] private RawImage fotoGrande;
    [SerializeField, Tooltip("La confirmación de si de verdad quieres descartar la foto")] private GameObject panelPreguntaTirar;

    [Header("Jugador")]
    [SerializeField, Tooltip("Se apaga mientras el álbum está abierto")] private PlayerMovement jugador;
    [SerializeField, Tooltip("Se apaga mientras el álbum está abierto")] private PlayerInteraction interaccion;

    private Texture pendiente; // La foto nueva que espera un hueco con el álbum lleno
    private int viendo = -1; // El hueco cuya foto se ve en grande (-1 = ninguno)

    private bool Abierto => panel.activeSelf;

    private void Start()
    {
        panel.SetActive(false);
        aviso.SetActive(false);
        foreach (RawImage hueco in huecos) hueco.enabled = false; // Los huecos vacíos no enseñan nada
        vistaPrevia.SetActive(false);
        vistaGrande.SetActive(false);
        panelPreguntaTirar.SetActive(false);
    }

    // En LateUpdate, como en PlayerInteraction, el ESC que cierra el álbum
    private void LateUpdate()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            if (Abierto) Cerrar();
            else if (jugador.enabled) Abrir(); // Solo si no hay otra interfaz abierta
        }
        else if (Abierto && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (panelPreguntaTirar.activeSelf) CancelarTirar();
            if (vistaGrande.activeSelf) CerrarVista();
            else Cerrar();
        }
    }

    // La llama la polaroid al hacer una foto. Se muestra y se decide que hacer con ella
    public void MostrarFoto(Texture foto)
    {
        pendiente = foto;
        fotoPrevia.texture = foto;
        vistaPrevia.SetActive(true);
        PararJuego();
    }

    // Botón Guardar de la vista previa
    public void GuardarFoto()
    {
        vistaPrevia.SetActive(false);

        RawImage libre = BuscarHuecoLibre();
        if (libre != null)
        {
            ColocarPendiente(libre);
            panel.SetActive(true);
        }
        else
        {
            PedirQueElija();
        }
    }

    // Botón Descartar de la vista previa
    public void DescartarFoto()
    {
        vistaPrevia.SetActive(false);
        DescartarPendiente();
        ReanudarJuego();
    }

    // La llama el botón de cada hueco, con un número empezando por 0
    public void Ver(int numero)
    {
        if (huecos[numero].texture == null) return; // Un hueco vacío no tiene nada que mostrar

        viendo = numero;
        fotoGrande.texture = huecos[numero].texture;
        vistaGrande.SetActive(true);
    }

    // Botón X de la vista en grande
    public void CerrarVista()
    {
        panelPreguntaTirar.SetActive(false);
        vistaGrande.SetActive(false);
        viendo = -1;
    }

    // Botón Sí de la confirmación. Con el álbum lleno, la foto nueva ocupa el hueco que queda libre
    public void TirarFoto()
    {
        RawImage hueco = huecos[viendo];
        Vaciar(hueco);
        if (pendiente != null) ColocarPendiente(hueco);
        CerrarVista();
    }

    // Botón papelera de la vista en grande. Confirmación antes de descartar la foto.
    public void PreguntarTirar()
    {
        panelPreguntaTirar.SetActive(true);
    }

    // Botón Cancelar de la pregunta
    public void CancelarTirar()
    {
        panelPreguntaTirar.SetActive(false);
    }

    private RawImage BuscarHuecoLibre()
    {
        foreach (RawImage hueco in huecos)
        {
            if (hueco.texture == null) return hueco;
        }
        return null; // Álbum lleno
    }

    // Con el álbum lleno se abre el álbum para que descartes una foto
    private void PedirQueElija()
    {
        aviso.SetActive(true);
        Abrir();
    } 

    private void Colocar(RawImage hueco, Texture foto)
    {
        hueco.texture = foto;
        hueco.enabled = true;
    }

    // Mete en el hueco la foto que estabamos esperando y quita el aviso de álbum lleno
    private void ColocarPendiente(RawImage hueco)
    {
        Colocar(hueco, pendiente);
        pendiente = null;
        aviso.SetActive(false);
    }

    // Borrar la foto de la memoria y deja el hueco vacío
    private void Vaciar(RawImage hueco)
    {
        Destroy(hueco.texture);
        hueco.texture = null;
        hueco.enabled = false;
    }

    private void Abrir()
    {
        panel.SetActive(true);
        PararJuego();
    }

    public void Cerrar()
    {
        CerrarVista();
        DescartarPendiente(); // Si se cierra sin elegir, la foto nueva se descarta
        aviso.SetActive(false);
        panel.SetActive(false);
        ReanudarJuego();
    }

    // Con el álbum abierto se bloquea el movimiento y se activa el cursor
    private void PararJuego()
    {
        jugador.enabled = false;
        interaccion.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Hace lo contrario de PararJuego()
    private void ReanudarJuego()
    {
        jugador.enabled = true;
        interaccion.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void DescartarPendiente()
    {
        if (pendiente == null) return;
        Destroy(pendiente);
        pendiente = null;
    }

    // Al salir de la escena, las fotos se borran de la memoria de la tarjeta gráfica. Unity no lo hace solo con las RenderTexture
    private void OnDestroy()
    {
        foreach (RawImage hueco in huecos)
        {
            if (hueco.texture != null) Destroy(hueco.texture);
        }
        DescartarPendiente();
    }
}
