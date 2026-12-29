using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Candado con casillas que se cambian con flechas. Sirve para cualquier cerradura del juego
public class PanelCandado : MonoBehaviour
{
    [Header("Código")]
    [SerializeField, Tooltip("La imagen de cada casilla, de izq a der")] Image[] casillas;
    [SerializeField, Tooltip("Lo que puede salir en cada casilla, en orden")] Sprite[] opciones;            
    [SerializeField, Tooltip("La solución, el número de opción de cada casilla, empezando en 0")] int[] combinacion;
    [SerializeField, Tooltip("El texto que aparece dependiendo del puzle")] TMP_Text mensaje;

    [Header("Fallos")]
    [SerializeField, Tooltip("Fallos seguidos antes de bloquearse. Con 0 no se bloquea nunca")] int fallosParaBloquear = 3;
    [SerializeField, Tooltip("Segundos que dura el bloqueo")] float esperaBloqueo = 10f;

    [Header("Avisos")]
    [SerializeField, Tooltip("Lo que pasa al acertar la solución")] private UnityEvent alAbrir;
    [SerializeField, Tooltip("Lo que pasa al cerrar el panel, se acierte o no. Normalmente, que la cámara vuelva a los ojos")] private UnityEvent alCerrar;

    int[] elegidos;
    int fallos;
    float bloqueadoHasta;
    string textoEnPantalla;
    bool resuelto;

    void Awake()
    {
        elegidos = new int[casillas.Length];
        textoEnPantalla = mensaje.text;
        Pintar();
    }

    // La llama la VistaCercana del objeto al llegar la cámara
    public void Abrir()
    {
        if (resuelto) return;
        gameObject.SetActive(true);
    }

    // Cierra el panel y avisa (con Esc o al acertar)
    public void Cerrar()
    {
        gameObject.SetActive(false);
        alCerrar.Invoke();
    }

    // Solo se ejecuta con el panel de candado abierto
    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame) Cerrar();

        // Cuando pasa el tiempo de bloqueo se puede volver a probar
        if (bloqueadoHasta > 0 && Time.time >= bloqueadoHasta)
        {
            bloqueadoHasta = 0;
            fallos = 0;
            mensaje.text = textoEnPantalla;
        }
    }
    
    // Las flechas. El número es la casilla, empezando en 0
    public void Subir(int casilla) => Mover(casilla, 1);
    public void Bajar(int casilla) => Mover(casilla, -1);

    void Mover(int casilla, int paso)
    {
        // Al pasar de la última opción vuelve a la primera y viceversa
        // Se suma Length antes del % para que al bajar desde 0 no salga un número negativo
        elegidos[casilla] = (elegidos[casilla] + paso + opciones.Length) % opciones.Length;
        Pintar();
    }

    // Pone en cada casilla la imagen de la opción elegida
    void Pintar()
    {
        for (int i = 0; i < casillas.Length; i++)
            casillas[i].sprite = opciones[elegidos[i]];
    }

    // El botón de comprobar
    public void Comprobar()
    {
        if (bloqueadoHasta > 0) return;

        // Al primer valor que no coincide cuenta un fallo y deja de mirar
        for (int i = 0; i < combinacion.Length; i++)
        {
            if (elegidos[i] != combinacion[i])
            {
                Fallo();
                return;
            }
        }
        resuelto = true;
        alAbrir.Invoke();
        Cerrar();
    }

    void Fallo()
    {
        if (fallosParaBloquear == 0)
        {
            mensaje.text = "Código incorrecto";
            return;
        }

        fallos++;
        if (fallos < fallosParaBloquear)
        {
            mensaje.text = "Código incorrecto (" + fallos + "/" + fallosParaBloquear + ")";
            return;
        }
        // Se guarda cuándo termina el bloqueo, Update lo quita al llegar ese momento
        bloqueadoHasta = Time.time + esperaBloqueo;
        mensaje.text = "Sistema bloqueado. Espera " + esperaBloqueo + " segundos";
    }
}
