using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

// Va en el mueble de los vinilos. Al interactuar, la cámara se acerca al hueco y, al llegar, las fundas se pueden señalar y sacar con el ratón. 
// Con ESC se guarda la funda sacada y, si no hay ninguna, la cámara vuelve a los ojos del jugador 
public class VistaVinilos : MonoBehaviour
{
    [Header("Cámara")]
    [SerializeField, Tooltip("La cámara del jugador")] private Transform camara;
    [SerializeField, Tooltip("Objeto vacío delante del hueco, dónde acaba la cámara y hacia dónde mira")] private Transform puntoVista;
    [SerializeField, Tooltip("Objeto vacío delante de la cámara donde se enseña la funda que se saca")] private Transform puntoFunda;
    [SerializeField, Tooltip("Segundos que tarda en acercarse y en volver")] private float duracion = 0.6f;
    [SerializeField, Tooltip("Cómo avanza el viaje (0 a 1) según el tiempo (0 a 1)")] private AnimationCurve curva = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Interfaz")]
    [SerializeField, Tooltip("Solo se activa mientras se miran los vinilos")] private PhysicsRaycaster raycaster;
    [SerializeField, Tooltip("El punto del centro de la pantalla. Se esconde mientras se miran los vinilos")] private GameObject crosshair;

    [Header("Jugador")]
    [SerializeField, Tooltip("Se apaga mientras se miran los vinilos")] private PlayerMovement jugador;
    [SerializeField, Tooltip("Se apaga mientras se miran los vinilos")] private PlayerInteraction interaccion;
    [SerializeField, Tooltip("Se apaga para que no devuelva la cámara a los ojos a mitad de la animación")] private CameraBob balanceo;

    private Vector3 posicionOjos;    // Dónde estaba la cámara antes de acercarse
    private Quaternion rotacionOjos;
    private float tiempo = 1f;       // Lo que lleva el viaje, de 0 a 1. Con 1 la cámara está quieta
    private bool posicionVinilos;    // True al acercarse, false al volver
    private bool mirando;            // True desde que la cámara llega a los vinilos hasta que se pulsa Esc
    private FundaVinilo fundaSacada; // La que está fuera del mueble. Null si no hay ninguna

    private bool Viajando => tiempo < 1f;
    public Transform PuntoFunda => puntoFunda;

    private void Update()
    {
        if (Viajando)
        {
            AvanzarViaje();
        }
        else if (mirando && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (fundaSacada != null)
            {
                GuardarFunda();
            }
            else Volver();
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
        ActivarFundas(false);
        EmpezarViaje(false);
    }

    // Lo llama la funda al hacer clic en ella. Solo puede haber una fuera (si había otra, vuelve a su sitio)
    public void Elegir(FundaVinilo funda)
    {
        if (funda == fundaSacada) return; // El segundo clic abrirá el vinilo (paso E)
        if (fundaSacada != null)
        {
            fundaSacada.Sacar(false);
        }
        fundaSacada = funda;
        funda.Sacar(true);
    }

    // La funda que estaba fuera vuelve a su hueco
    private void GuardarFunda()
    {
        fundaSacada.Sacar(false);
        fundaSacada = null;    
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
            ActivarFundas(true);
        }
        else BloquearJugador(false);
    }

    // Al llegar se puede señalar las fundas con el ratón. Al irse, no
    private void ActivarFundas(bool activas)
    {
        mirando = activas;
        raycaster.enabled = activas;
        LiberarRaton(activas);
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
