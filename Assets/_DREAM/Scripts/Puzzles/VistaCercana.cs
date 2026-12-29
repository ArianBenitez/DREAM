using UnityEngine;
using UnityEngine.Events;

// Acerca la cámara del jugador a un objeto y, al llegar, suelta el ratón para usarlo. Con Volver() la cámara regresa a los ojos.
// Va en cada objeto que se mire de cerca: el mueble de los vinilos, el maletín y el maletero
public class VistaCercana : MonoBehaviour
{
    [Header("Cámara")]
    [SerializeField, Tooltip("La cámara del jugador")] private Transform camara;
    [SerializeField, Tooltip("Objeto vacío delante del objeto, dónde acaba la cámara y hacia dónde mira")] private Transform puntoVista;
    [SerializeField, Tooltip("Segundos que tarda en acercarse y en volver")] private float duracion = 0.6f;
    [SerializeField, Tooltip("Cómo avanza la animación (0 a 1) según el tiempo (0 a 1)")] private AnimationCurve curva = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [SerializeField, Tooltip("El punto del centro de la pantalla. Se esconde mientras se mira de cerca")] private GameObject crosshair;


    [Header("Jugador")]
    [SerializeField, Tooltip("Se apaga mientras se mira de cerca")] private PlayerMovement jugador;
    [SerializeField, Tooltip("Se apaga mientras se mira de cerca")] private PlayerInteraction interaccion;
    [SerializeField, Tooltip("Se apaga para que no devuelva la cámara a los ojos en mitad de la animación")] private CameraBob balanceo;

    [Header("Avisos")]
    [SerializeField, Tooltip("Lo que pasa cuando la cámara llega al punto de vista")] private UnityEvent alLlegar;
    [SerializeField, Tooltip("Lo que pasa justo cuando la cámara empieza a volver")] private UnityEvent alVolver;

    private Vector3 posicionOjos;    // Dónde estaba la cámara antes de acercarse
    private Quaternion rotacionOjos;
    private float tiempo = 1f;       // Lo que lleva de animación, de 0 a 1. Con 1 la cámara está quieta
    private bool acercandose;        // True al acercarse, false al volver

    private bool Viajando => tiempo < 1f;
    public bool Mirando { get; private set; } // True desde que la cámara llega hasta que se llama a Volver

    private void Update()
    {
        if (Viajando) AvanzarViaje();
    }

    // Se llama desde el On Interact del objeto
    public void Acercar()
    {
        if (Viajando || Mirando) return;
        posicionOjos = camara.position;
        rotacionOjos = camara.rotation;
        BloquearJugador(true);
        EmpezarViaje(true);
    }

    // La llama quien use la vista cuando el jugador quiere irse
    public void Volver()
    {
        if (!Mirando) return;
        Mirando = false;
        LiberarRaton(false);
        alVolver.Invoke();
        EmpezarViaje(false);
    }

    private void EmpezarViaje(bool acercarse)
    {
        acercandose = acercarse;
        tiempo = 0f;
    }

    // Mueve la cámara un frame y, al terminar la animación, hace lo que toca según hacia dónde iba
    private void AvanzarViaje()
    {
        tiempo = Mathf.Min(tiempo + Time.deltaTime / duracion, 1f);
        float avance = curva.Evaluate(tiempo);
        ColocarCamara(acercandose ? avance : 1f - avance);
        if (!Viajando) Llegar();
    }

    // 0 = en los ojos del jugador, 1 = en el punto de vista
    private void ColocarCamara(float avance)
    {
        camara.position = Vector3.Lerp(posicionOjos, puntoVista.position, avance);
        camara.rotation = Quaternion.Slerp(rotacionOjos, puntoVista.rotation, avance);
    }

    // Al llegar suelta el ratón y avisa. Al volver a los ojos, el jugador recupera el control
    private void Llegar()
    {
        if (acercandose)
        {
            Mirando = true;
            LiberarRaton(true);
            alLlegar.Invoke();
        }
        else BloquearJugador(false);
    }

    // Mientras se mira de cerca el jugador no se mueve ni interactúa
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
