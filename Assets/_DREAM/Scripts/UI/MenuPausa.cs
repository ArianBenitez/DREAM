using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Va en el HUD. Para el juego y enseña el menú de pausa. Con ESC se abre y se cierra
public class MenuPausa : MonoBehaviour
{
    [Header("Menú de pausa")]
    [SerializeField, Tooltip("El panel del menú de pausa. Empieza apagado")] private GameObject panelPausa;
    [SerializeField, Tooltip("El menú con los botones. Se esconde mientras la libreta está abierta")] private GameObject panelMenu;
    [SerializeField, Tooltip("La libreta de configuración. Empieza apagada")] private MenuConfiguracion menuConfiguracion;
    [SerializeField, Tooltip("La confirmación de si de verdad quieres salir del juego")] private GameObject panelPreguntaSalir;
    [SerializeField, Tooltip("La confirmación de si de verdad quieres reiniciar la partida")] private GameObject panelPreguntaReiniciar;

    [Header("Jugador")]
    [SerializeField, Tooltip("Se apaga mientras la pausa está abierta")] private PlayerMovement movimientoJugador;
    [SerializeField, Tooltip("Se apaga mientras la pausa está abierta")] private PlayerInteraction interaccionJugador;

    [Header("Guardar")]
    [SerializeField, Tooltip("El texto que indica que la partida se ha guardado. Empieza apagado")] private GameObject avisoPartidaGuardada;
    [SerializeField, Tooltip("Segundos que se ve el aviso")] private float duracionAviso = 2f;

    private bool habiaInterfazAbierta; // Si en el frame anterior había una interfaz abierta
    private float avisoRestante;       // Lo que le queda al aviso en pantalla

    private bool PausaAbierta => panelPausa.activeSelf;
    private bool InterfazAbierta => !movimientoJugador.enabled;
    private bool PuedeAbrirse => !habiaInterfazAbierta; // Así el ESC que cierra otra interfaz no abre también la pausa
    private bool PulsadoEsc => Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;

    private void Start()
    {
        panelPausa.SetActive(false);
        panelPreguntaSalir.SetActive(false);
        panelPreguntaReiniciar.SetActive(false);
        menuConfiguracion.gameObject.SetActive(false);
        avisoPartidaGuardada.SetActive(false);
    }

    private void LateUpdate()
    {
        if (PulsadoEsc)
        {
            if (PausaAbierta) Atras();
            else if (PuedeAbrirse) AbrirPausa();
        }
        habiaInterfazAbierta = InterfazAbierta; // Se guarda para el frame siguiente
        ApagarAviso();
    }

    // Botón Volver al juego
    public void CerrarPausa()
    {
        panelPausa.SetActive(false);
        ReanudarJuego();
    }

    // Botón Guardar. De momento solo enseña el aviso, todavía no guarda nada
    public void GuardarPartida()
    {
        avisoPartidaGuardada.SetActive(true);
        avisoRestante = duracionAviso;
    }

    // Botón Configuración
    public void AbrirConfiguracion()
    {
        panelMenu.SetActive(false);
        menuConfiguracion.Abrir();
    }

    // Se llama desde el Al Cerrar de la libreta
    public void MostrarMenu()
    {
        panelMenu.SetActive(true);
    }

    // Botón Salir. Confirmación antes de cerrar el juego
    public void PreguntarSalir()
    {
        panelPreguntaSalir.SetActive(true);
    }

    // Botón Cancelar de la pregunta de salir
    public void CancelarSalir()
    {
        panelPreguntaSalir.SetActive(false);
    }

    // Botón Sí de la pregunta de salir
    public void SalirDelJuego()
    {
        Application.Quit(); // Solo se hace algo en el ejecutable, en el editor no
    }

    // Botón Reiniciar la partida. Confirmación antes de perder lo que se lleva hecho
    public void PreguntarReiniciar()
    {
        panelPreguntaReiniciar.SetActive(true);
    }

    // Botón Cancelar de la pregunta de reiniciar
    public void CancelarReiniciar()
    {
        panelPreguntaReiniciar.SetActive(false);
    }

    // Botón Sí de la pregunta de reiniciar. Vuelve a cargar la escena en la que se está
    public void ReiniciarPartida()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Un paso atrás con ESC cierra la pregunta que haya abierta, va atrás en la libreta o, si no hay nada, cierra la pausa
    private void Atras()
    {
        if (panelPreguntaSalir.activeSelf) CancelarSalir();
        else if (panelPreguntaReiniciar.activeSelf) CancelarReiniciar();
        else if (menuConfiguracion.Abierta) menuConfiguracion.Atras();
        else CerrarPausa();
    }

    // Cuenta atrás hasta que desaparece el aviso. Cuenta también con el juego en pausa
    private void ApagarAviso()
    {
        if (avisoRestante <= 0f) return;
        avisoRestante -= Time.unscaledDeltaTime;
        if (avisoRestante <= 0f) avisoPartidaGuardada.SetActive(false);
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
