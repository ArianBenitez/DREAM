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

    [Header("Al acertar")]
    [SerializeField, Tooltip("Lo que pasa al acertar el código, en cuanto el maletín vuelve al suelo")] private UnityEvent alAbrir;

    [Header("Al cerrar")]
    [SerializeField, Tooltip("Lo que pasa al cerrar el panel, se acierte o no. En el maletín, que el maletín vuelve al suelo")] private UnityEvent alCerrar;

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

    // Se llama desde el AlLlegar del maletín
    public void Abrir()
    {
        if (resuelto) return;
        Mostrar(true);
    }

    // Cierra el panel y avisa (con Esc o al acertar)
    public void Cerrar()
    {
        Mostrar(false);
        alCerrar.Invoke();
    }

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
    }

    // La llama VistaCercana cuando el maletín ha vuelto al suelo. Si se acertó el código, es ahora cuando se abre
    public void AbrirSiEstaResuelto()
    {
        if (resuelto) alAbrir.Invoke();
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

    // Enseña u oculta el panel.
    private void Mostrar(bool abierto)
    {
        gameObject.SetActive(abierto);
        mensaje.text = "";
    }

    // Solo deja escribir letras y números, y siempre en mayúscula. '\0' significa "no escribas nada"
    private char AMayuscula(string texto, int posicion, char letra)
    {
        return char.IsLetterOrDigit(letra) ? char.ToUpper(letra) : '\0';
    }
}
