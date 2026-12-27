using UnityEngine;
using UnityEngine.InputSystem;

// Va en el mueble de los vinilos. Al interactuar, la cámara se acerca al hueco y, al llegar, sale la interfaz de las fundas con el mismo 
// encuadre. Con Esc la cámara vuelve a los ojos del jugador
public class VistaVinilos : MonoBehaviour
{
    [Header("Cámara")]
    [SerializeField, Tooltip("La cámara del jugador")] private Transform camara;
    [SerializeField, Tooltip("Objeto vacío delante del hueco, dónde acaba la cámara y hacia dónde mira")] private Transform puntoVista;
    [SerializeField, Tooltip("Segundos que tarda en acercarse y en volver")] private float duracion = 0.6f;
    [SerializeField, Tooltip("Cómo avanza el viaje (0 a 1) según el tiempo (0 a 1)")] private AnimationCurve curva = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Interfaz")]
    [SerializeField, Tooltip("La interfaz de las fundas. Sale cuando la cámara se ha acercado")] private GameObject panelVinilos;
    [SerializeField, Tooltip("El punto del centro de la pantalla. Se esconde mientras se miran los vinilos")] private GameObject crosshair;

    [Header("Jugador")]
    [SerializeField, Tooltip("Se apaga mientras se miran los vinilos")] private PlayerMovement jugador;
    [SerializeField, Tooltip("Se apaga mientras se miran los vinilos")] private PlayerInteraction interaccion;
    [SerializeField, Tooltip("Se apaga para que no devuelva la cámara a los ojos a mitad de la animación")] private CameraBob balanceo;

    private Vector3 posicionOjos;    // Dónde estaba la cámara antes de acercarse
    private Quaternion rotacionOjos;
    private float tiempo = 1f;       // Lo que lleva el viaje, de 0 a 1. Con 1 la cámara está quieta
    private bool posicionVinilos;    // True al acercarse, false al volver

    private bool Viajando => tiempo < 1f;
    private bool Mirando => panelVinilos.activeSelf;

    private void Update()
    {
        if (Viajando)
        {
            AvanzarViaje();
        }
        else if (Mirando && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Volver();
        }
    }

    // Se llama desde el On Interact del mueble
    public void Acercar()
    {
        posicionOjos = camara.position;
        rotacionOjos = camara.rotation;
        BloquearJugador(true);
        EmpezarViaje(true);
    }

    // Quita las fundas y la cámara vuelve a los ojos
    private void Volver()
    {
        MostrarInterfaz(false);
        EmpezarViaje(false);
    }

    private void EmpezarViaje(bool acercarse)
    {
        posicionVinilos = acercarse;
        tiempo = 0f;
    }

    // Mueve la cámara un frame y, al terminar el viaje, hace lo que toca según hacia dónde iba
    private void AvanzarViaje()
    {
        tiempo = Mathf.Min(tiempo + Time.deltaTime / duracion, 1f);
        float avance = curva.Evaluate(tiempo);
        ColocarCamara(posicionVinilos ? avance : 1f - avance);
        if (!Viajando)
        {
            Llegar();
        }
    }

    // 0 = en los ojos del jugador, 1 = en el punto de vista
    private void ColocarCamara(float avance)
    {
        camara.position = Vector3.Lerp(posicionOjos, puntoVista.position, avance);
        camara.rotation = Quaternion.Slerp(rotacionOjos, puntoVista.rotation, avance);
    }

    // Al llegar a los vinilos salen las fundas. Al volver a los ojos, el jugador recupera el control
    private void Llegar()
    {
        if (posicionVinilos)
        {
            MostrarInterfaz(true);
        }
        else BloquearJugador(false);
    }

    private void MostrarInterfaz(bool visible)
    {
        panelVinilos.SetActive(visible);
        LiberarRaton(visible);
    }

    // Mientras se miran los vinilos el movimiento del jugador está bloqueado
    private void BloquearJugador(bool bloqueado)
    {
        jugador.enabled = !bloqueado;
        interaccion.enabled = !bloqueado;
        balanceo.enabled = !bloqueado;
        crosshair.SetActive(!bloqueado);
    }

    private void LiberarRaton(bool libre)
    {
        Cursor.lockState = libre ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = libre;
    }
}
