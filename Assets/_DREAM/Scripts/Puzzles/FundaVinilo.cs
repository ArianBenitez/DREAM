using UnityEngine;
using UnityEngine.EventSystems;

// Va en el prefab de la funda. Con el ratón encima asoma, y al hacer clic sale del mueble y gira para enseñar la portada
public class FundaVinilo : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Header("Asomar")]
    [SerializeField, Tooltip("Lo que asoma la funda con el ratón encima, en metros")] private float asomar = 0.05f;
    [SerializeField, Tooltip("Lo rápido que sale y entra. Más alto, más rápido")] private float suavizado = 12f;

    [Header("Sacar")]
    [SerializeField, Tooltip("Lo que sale recta antes de ir al centro, en metros. Tiene que salir lo bastante para no chocar con las de al lado")] private float sacar = 0.3f;
    [SerializeField, Tooltip("Grados que gira al salir. Con -70 enseña la portada a la cámara")] private float giro = -70f;
    [SerializeField, Tooltip("Segundos que tarda en salir y girar")] private float duracion = 0.5f;

    [Header("Vinilo")]
    [SerializeField, Tooltip("La imagen del vinilo con sus canciones.")] private Sprite vinilo;

    private VistaVinilos vista;
    private Vector3 reposo;             // Dónde está colocada en el mueble
    private Quaternion rotacionReposo;
    private bool encima;
    private bool sacada;
    private float asomado;             // Lo que asoma ahora mismo, en metros
    private float avance;              // 0 dentro del mueble, 1 fuera y girada

    private float AsomarObjetivo => encima && !sacada ? asomar : 0f;
    private float Salida => Mathf.SmoothStep(0f, 1f, avance * 2f);      // La primera mitad del avance sale recta
    private float Vuelta => Mathf.SmoothStep(0f, 1f, avance * 2f - 1f); // y la segunda viaja al centro girando
    public Sprite Vinilo => vinilo;

    private void Awake()
    {
        vista = GetComponentInParent<VistaVinilos>();
        reposo = transform.localPosition;
        rotacionReposo = transform.localRotation;
    }

    private void Update()
    {
        Avanzar();
        Colocar();
    }

    // Unity las llama por el Physics Raycaster de la cámara
    public void OnPointerEnter(PointerEventData evento) => encima = true;
    public void OnPointerExit(PointerEventData evento) => encima = false;
    public void OnPointerClick(PointerEventData evento) => vista.Elegir(this);

    // Lo llama VistaVinilos. True para sacarla, false para guardarla
    public void Sacar(bool fuera)
    {
        sacada = fuera;
    }

    // Acerca lo que asoma y lo que ha salido a donde tienen que estar, un poco cada frame
    private void Avanzar()
    {
        asomado = Mathf.Lerp(asomado, AsomarObjetivo, Time.deltaTime * suavizado);
        avance = Mathf.MoveTowards(avance, sacada ? 1f : 0f, Time.deltaTime / duracion);
    }

    // Hacia fuera del mueble es el +Z de Fila_Fundas. El giro es sobre el eje vertical del mueble, no sobre el del FBX
    private void Colocar()
    {
        Vector3 fuera = reposo + Vector3.forward * Mathf.Lerp(asomado, sacar, Salida);
        Vector3 centro = transform.parent.InverseTransformPoint(vista.PuntoFunda.position);
        transform.localPosition = Vector3.Lerp(fuera, centro, Vuelta);
        transform.localRotation = Quaternion.Euler(0f, giro * Vuelta, 0f) * rotacionReposo;
    }
}
