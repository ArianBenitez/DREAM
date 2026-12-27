using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

// Va en Panel_Maletin. El jugador escribe un código en cada casilla y, si acierta, el maletín se abre
public class PanelMaletin : MonoBehaviour
{
    [Header("Código")]
    [SerializeField, Tooltip("Los campos de texto de cada casilla, de izq a der")] private TMP_InputField[] casillas;
    [SerializeField, Tooltip("La solución de cada casilla, en el mismo orden y en mayúsculas")] private string[] combinacion;
    [SerializeField, Tooltip("El texto donde sale el aviso al fallar")] private TMP_Text mensaje;

    [Header("Jugador")]
    [SerializeField, Tooltip("Se apaga mientras el panel está abierto")] private PlayerMovement jugador;
    [SerializeField, Tooltip("Se apaga mientras el panel está abierto")] private PlayerInteraction interaccion;

    [Header("Al acertar")]
    [SerializeField, Tooltip("Lo que pasa cuando el código es correcto")] private UnityEvent alAbrir;

    private bool resuelto;

    // Cada casilla pasa por AMayuscula todo lo que se escribe en ella
    private void Awake()
    {
        foreach (TMP_InputField casilla in casillas)
        {
            casilla.onValidateInput = AMayuscula;
        }
    }

    // Solo funciona con el panel abierto
    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame) 
        {
            Cerrar();
        }
        else if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            SaltarALaSiguiente();
        }
    }

    // Se llama desde el On Interact del maletín
    public void Abrir()
    {
        if (resuelto) return;
        Mostrar(true);
    }

    public void Cerrar() => Mostrar(false);

    // El botón para abrir. Si el código está bien, cierra el panel y avisa
    public void Comprobar()
    {
        if (!CodigoCorrecto())
        {
            mensaje.text = "Código incorrecto";
            return;
        }
        resuelto = true;
        Cerrar();
        alAbrir.Invoke();
    }

    // Mira casilla a casilla si lo escrito coincide con la solución
    private bool CodigoCorrecto()
    {
        for (int i = 0; i < casillas.Length; i++)
        {
            if (casillas[i].text != combinacion[i])
            {
                return false;
            }
        }
        return true;
    }

    // Con TAB se pasa a la siguiente de la derecha. Desde la última, o si no hay ninguna elegida, a la primera
    private void SaltarALaSiguiente()
    {
        int siguiente = (CasillaActiva() + 1) % casillas.Length;
        casillas[siguiente].Select();
    }

    // La casilla en la que se está escribiendo, o -1 si no hay ninguna
    private int CasillaActiva()
    {
        for (int i = 0; i < casillas.Length; i++)
        {
            if ( casillas[i].isFocused)
            {
                return i;
            }
        }
        return -1;
    }

    // Enseña u oculta el panel. Mientras está abierto, el jugador no se mueve y el ratón queda libre para escribir
    private void Mostrar(bool abierto)
    {
        gameObject.SetActive(abierto);
        jugador.enabled = !abierto;
        interaccion.enabled = !abierto;
        LiberarRaton(abierto);
        mensaje.text = "";
    }

    private void LiberarRaton(bool libre)
    {
        Cursor.lockState = libre ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = libre;
    }

    // Solo deja escribir letras y números, y siempre en mayúscula. '\0' significa "no escribas nada"
    private char AMayuscula(string texto, int posicion, char letra)
    {
        return char.IsLetterOrDigit(letra) ? char.ToUpper(letra) : '\0';
    }
}
