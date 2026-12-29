using UnityEngine;
using UnityEngine.Events;

// Acerca un objeto a la vista y, al llegar, suelta el ratón para usarlo. Con Volver todo regresa a su sitio. 
// Con objetos grandes (mueble de vinilos, maletero) lo que se mueve es la cámara.
// Con objetos que se pueden coger (maletín), el propio objeto
public class VistaCercana : MonoBehaviour
{
    [Header("Animación")]
    [SerializeField, Tooltip("Lo que viaja: la cámara si el objeto es grande, o el propio objeto si se puede coger")] private Transform queSeMueve;
    [SerializeField, Tooltip("Dónde acaba lo que viaja. Para la cámara, un vacío delante del objeto, para un objeto que se coge, un vacío hijo de la cámara")] private Transform destino;
    [SerializeField, Tooltip("Segundos que tarda en acercarse y en volver")] private float duracion = 0.6f;
    [SerializeField, Tooltip("Cómo avanza la animación (0 a 1) según el tiempo (0 a 1)")] private AnimationCurve curva = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [SerializeField, Tooltip("El punto del centro de la pantalla. Se esconde mientras se mira de cerca")] private GameObject crosshair;


    [Header("Jugador")]
    [SerializeField, Tooltip("Se apaga mientras se mira de cerca")] private PlayerMovement jugador;
    [SerializeField, Tooltip("Se apaga mientras se mira de cerca")] private PlayerInteraction interaccion;
    [SerializeField, Tooltip("Se apaga para que no devuelva la cámara a los ojos en mitad de la animación")] private CameraBob balanceo;

    [Header("Avisos")]
    [SerializeField, Tooltip("Lo que pasa cuando lo que viaja llega al punto de vista")] private UnityEvent alLlegar;
    [SerializeField, Tooltip("Lo que pasa justo cuando lo que viaja empieza a volver")] private UnityEvent alVolver;
    [SerializeField, Tooltip("Lo que pasa cuando lo que viaja ha vuelto a su sitio y el jugador recupera el control")] private UnityEvent alTerminarVuelta;

    private Vector3 posicionInicial;    // Dónde estaba lo que viaja antes de empezar
    private Quaternion rotacionInicial;
    private float tiempo = 1f;       // Lo que lleva de animación, de 0 a 1. Con 1 todo está quieto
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
        posicionInicial = queSeMueve.position;
        rotacionInicial = queSeMueve.rotation;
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
        Colocar(acercandose ? avance : 1f - avance);
        if (!Viajando) Llegar();
    }

    // 0 = en su sitio, 1 = en el destino
    private void Colocar(float avance)
    {
        queSeMueve.position = Vector3.Lerp(posicionInicial, destino.position, avance);
        queSeMueve.rotation = Quaternion.Slerp(rotacionInicial, destino.rotation, avance);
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
        else 
        {
            BloquearJugador(false);
            alTerminarVuelta.Invoke();
        }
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
