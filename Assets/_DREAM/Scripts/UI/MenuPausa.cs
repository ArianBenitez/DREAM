using UnityEngine;
using UnityEngine.InputSystem;

// Va en el HUD. Para el juego y enseña el menú de pausa. Con ESC se abre y se cierra
public class MenuPausa : MonoBehaviour
{
    [Header("Menú de pausa")]
    [SerializeField, Tooltip("El panel del menú de pausa. Empieza apagado")] private GameObject panelPausa;

    [Header("Jugador")]
    [SerializeField, Tooltip("Se apaga mientras la pausa está abierta")] private PlayerMovement movimientoJugador;
    [SerializeField, Tooltip("Se apaga mientras la pausa está abierta")] private PlayerInteraction interaccionJugador;

    private bool habiaInterfazAbierta; // Si en el frame anterior había una interfaz abierta

    private bool PausaAbierta => panelPausa.activeSelf;
    private bool InterfazAbierta => !movimientoJugador.enabled;
    private bool PuedeAbrirse => !habiaInterfazAbierta; // Así el ESC que cierra otra interfaz no abre también la pausa
    private bool PulsadoEsc => Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;

    private void Start()
    {
        panelPausa.SetActive(false);
    }

    private void LateUpdate()
    {
        if (PulsadoEsc)
        {
            if (PausaAbierta) CerrarPausa();
            else if (PuedeAbrirse) AbrirPausa();
        }
        habiaInterfazAbierta = InterfazAbierta; // Se guarda para el frame siguiente
    }

    // Botón Volver al juego
    public void CerrarPausa()
    {
        panelPausa.SetActive(false);
        ReanudarJuego();
    }

    private void AbrirPausa()
    {
        panelPausa.SetActive(true);
        PararJuego();
    }

    // Con la pausa abierta se para el tiempo, se bloquea el movimiento y se activa el cursor
    private void PararJuego()
    {
        Time.timeScale = 0f;
        movimientoJugador.enabled = false;
        interaccionJugador.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Hace lo contrario de PararJuego()
    private void ReanudarJuego()
    {
        Time.timeScale = 1f;
        movimientoJugador.enabled = true;
        interaccionJugador.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Al salir de la escena el tiempo vuelve a correr. Unity no lo hace solo y la siguiente escena empezaría parada
    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
