using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

// Va en el HUD. Guarda las fotos de la polaroid en sus huecos. Con TAB se abre y se cierra
public class Album : MonoBehaviour
{
    [Header("Interfaz")]
    [SerializeField, Tooltip("El panel del álbum. Empieza apagado")] private GameObject panel;
    [SerializeField, Tooltip("Las imágenes donde se ve cada foto, en orden")] private RawImage[] huecos;
    [SerializeField, Tooltip("El texto que indica que has llegado al límite de imágenes")] private GameObject aviso;

    [Header("Jugador")]
    [SerializeField, Tooltip("Se apaga mientras el álbum está abierto")] private PlayerMovement jugador;
    [SerializeField, Tooltip("Se apaga mientras el álbum está abierto")] private PlayerInteraction interaccion;

    private Texture pendiente; // La foto nueva que espera un hueco con el álbum lleno

    private bool Abierto => panel.activeSelf;

    private void Start()
    {
        panel.SetActive(false);
        aviso.SetActive(false);
        foreach (RawImage hueco in huecos) hueco.enabled = false; // Los huecos vacíos no enseñan nada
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
            Cerrar();
        }
    }

    // La llama la polaroid al hacer una foto
    public void Guardar(Texture foto)
    {
        RawImage libre = BuscarHuecoLibre();
        if(libre != null) Colocar(libre, foto);
        else PedirQueElija(foto);
    }

    // La llama el botón de cada hueco, con un número empezando por 0
    public void Elegir(int numero)
    {
        if (pendiente == null) return; // Sin una foto nueva esperando, pulsar un hueco no hace nada

        Destroy(huecos[numero].texture); // La foto vieja ya no se usa, se borra de la memoria
        Colocar(huecos[numero], pendiente);
        pendiente = null;
        Cerrar();
    }

    private RawImage BuscarHuecoLibre()
    {
        foreach (RawImage hueco in huecos)
        {
            if (hueco.texture == null) return hueco;
        }
        return null; // Álbum lleno
    }

    // Con el álbum lleno, la foto espera y se abre el álbum para que descartes una foto
    private void PedirQueElija(Texture foto)
    {
        pendiente = foto;
        aviso.SetActive(true);
        Abrir();
    } 

    private void Colocar(RawImage hueco, Texture foto)
    {
        hueco.texture = foto;
        hueco.enabled = true;
    }

    private void Abrir()
    {
        panel.SetActive(true);
        PararJuego();
    }

    private void Cerrar()
    {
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
