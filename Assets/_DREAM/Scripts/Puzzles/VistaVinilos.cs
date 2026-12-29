using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Va en el mueble de los vinilos, junto a VistaCercana. Cuando la cámara llega, las fundas se pueden señalar y sacar con el ratón, y con dos 
// clics se ve su vinilo.
// ESC o un clic fuera van un paso atrás: cierran el vinilo y luego guardan la funda. Solo ESC sale de la vista
[RequireComponent(typeof(VistaCercana))]
public class VistaVinilos : MonoBehaviour
{
    [Header("Fundas")]
    [SerializeField, Tooltip("Objeto vacío delante de la cámara donde se enseña la funda que se saca")] private Transform puntoFunda;

    [Header("Interfaz")]
    [SerializeField, Tooltip("Solo se activa mientras se miran los vinilos")] private PhysicsRaycaster raycaster;
    [SerializeField, Tooltip("El panel que enseña el vinilo de la funda sacada. Empieza apagado")] private GameObject panelVinilo;
    [SerializeField, Tooltip("La imagen del panel donde se pone el vinilo")] private Image imagenVinilo;
    [SerializeField, Tooltip("La leyenda de Esc para volver. Sale mientras hay una funda fuera")] private GameObject leyenda;
    [SerializeField, Tooltip("La parte de la leyenda que dice Abrir funda. Se esconde con el vinilo abierto")] private GameObject leyendaAbrir;

    private VistaCercana vista;
    private FundaVinilo fundaSacada; // La que está fuera del mueble. Null si no hay ninguna

    private bool ViniloAbierto => panelVinilo.activeSelf;
    private bool ClicEnVacio => Mouse.current.leftButton.wasPressedThisFrame && !EventSystem.current.IsPointerOverGameObject();
    public Transform PuntoFunda => puntoFunda;

    private void Awake()
    {
        vista = GetComponent<VistaCercana>();
    }

    // Solo escucha mientras la cámara está en los vinilos
    private void Update()
    {
        if (!vista.Mirando) return;
        if (Keyboard.current.escapeKey.wasPressedThisFrame) Atras();
        else if (ClicEnVacio && fundaSacada != null && !ViniloAbierto) GuardarFunda();
    }

    // Lo llaman los avisos de VistaCercana. True al llegar, false al empezar a volver
    public void ActivarFundas(bool activas) => raycaster.enabled = activas;

    // Un paso atrás con Esc cierra el vinilo, guarda la funda o sale de la vista, lo primero que haya abierto
    private void Atras()
    {
        if (ViniloAbierto) CerrarVinilo();
        else if (fundaSacada != null) GuardarFunda();
        else vista.Volver();
    }

    // Lo llama el botón del fondo al hacer clic fuera del vinilo
    public void CerrarVinilo() => MostrarVinilo(false);

    // Lo llama la funda al hacer clic en ella. Solo puede haber una fuera (si había otra, vuelve a su sitio)
    public void Elegir(FundaVinilo funda)
    {
        if (funda == fundaSacada)
        {
            AbrirVinilo(funda); // Segundo clic en la que ya está fuera
            return;
        }
        if (fundaSacada != null)
        {
            fundaSacada.Sacar(false);
        }
        fundaSacada = funda;
        funda.Sacar(true);
        leyenda.SetActive(true);
    }

    // La funda que estaba fuera vuelve a su hueco
    private void GuardarFunda()
    {
        fundaSacada.Sacar(false);
        fundaSacada = null;
        leyenda.SetActive(false);
    }

    // Enseña el vinilo de la funda. Las de relleno no tienen y solo avisan
    private void AbrirVinilo(FundaVinilo funda)
    {
        if (funda.Vinilo == null)
        {
            Mensajes.Decir("Está vacía");
            return;
        }
        imagenVinilo.sprite = funda.Vinilo;
        MostrarVinilo(true);
    }

    // Con el vinilo abierto las fundas dejan de reaccionar al ratón
    private void MostrarVinilo(bool visible)
    {
        panelVinilo.SetActive(visible);
        raycaster.enabled = !visible;
        leyendaAbrir.SetActive(!visible);
    }
}
