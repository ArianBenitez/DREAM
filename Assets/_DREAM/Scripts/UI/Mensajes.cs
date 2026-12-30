using UnityEngine;
using TMPro;

// Va en el HUD. Enseña una frase un par de segundos en el texto de mensajes, por ejemplo cuando algo no se puede hacer.
public class Mensajes : MonoBehaviour
{
    [SerializeField] private TMP_Text texto;      // El texto del HUD donde sale la frase
    [SerializeField] private float duracion = 2f; // Segundos que se ve
    
    private static Mensajes actual; // El mensaje de la escena actual para poder llamarlo desde cualquier script
    private float tiempoRestante;   // Tiempo que le queda a la frase en pantalla

    private void Awake()
    {
        actual = this;
        texto.enabled = false; // Empieza escondido
    }

    private void Update()
    {
        if (tiempoRestante <= 0f) return;
        tiempoRestante -= Time.unscaledDeltaTime; // Cuenta también con el juego en pausa
        if (tiempoRestante <= 0f) texto.enabled = false;
    }

    // Se puede llamar desde On Interact del Inspector
    public void Mostrar(string frase)
    {
        texto.text = frase;
        texto.enabled = true;
        tiempoRestante = duracion; // Si ya había una frase, la nueva la sustituye y vuelve a contar desde el principio
    }

    // Para los scripts, sin tener que enlazar nada en el Inspector
    public static void Decir(string frase)
    {
        if (actual != null) actual.Mostrar(frase);
        else Debug.Log(frase); // En las escenas sin texto de mensajes, sale por consola y no da error
    }
}
