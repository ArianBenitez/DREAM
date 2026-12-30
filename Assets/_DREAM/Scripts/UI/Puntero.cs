using UnityEngine;
using UnityEngine.UI;

// Va en el Crosshair del HUD. Agranda el puntero cuando el jugador mira algo con lo que puede interactuar
public class Puntero : MonoBehaviour
{
    [Header("Sin mirar nada")]
    [SerializeField, Tooltip("El dibujo del puntero")] private Sprite spriteNormal;
    [SerializeField, Tooltip("Lo que mide el puntero, en píxeles")] private float medidaNormal = 8f;
    [SerializeField, Tooltip("El color del puntero")] private Color colorNormal = new Color(1f, 1f, 1f, 0.7f);

    [Header("Mirando algo interactuable")]
    [SerializeField, Tooltip("Los dibujos de la animación, en orden")] private Sprite[] frames;
    [SerializeField, Tooltip("Lo que mide el puntero, en píxeles")] private float medidaMirando = 40f;
    [SerializeField, Tooltip("El color del puntero")] private Color colorMirando = Color.white;
    [SerializeField, Tooltip("Segundos que tarda en dibujarse entero")] private float duracion = 0.4f;

    private static Puntero actual; // El de la escena actual, para poder llamarlo desde cualquier script
    private Image imagen;
    private float avance;          // Lo que lleva dibujado, de 0 (el punto) a 1 (entero)
    private float objetivo;        // Hacia dónde va: 1 si mira algo, 0 si no

    private void Awake()
    {
        actual = this;
        imagen = GetComponent<Image>();
        Pintar();
    }

    // La llama PlayerInteraction cuando el jugador empieza o deja de mirar algo interactuable
    public static void Resaltar(bool mirando)
    {
        if (actual != null) actual.objetivo = mirando ? 1f : 0f; // En las escenas sin este puntero no pasa nada
    }

    // Avanza la animación hacia su objetivo. Al dejar de mirar va hacia atrás
    private void Update()
    {
        if (avance == objetivo) return;

        avance = Mathf.MoveTowards(avance, objetivo, Time.unscaledDeltaTime / duracion);
        Pintar();
    }

    // Pone el punto normal o el frame que toca según lo que lleva dibujado
    private void Pintar()
    {
        bool animando = avance > 0f && frames.Length > 0;
        int numero = Mathf.Min((int)(avance * frames.Length), frames.Length - 1);

        imagen.sprite = animando ? frames[numero] : spriteNormal;
        imagen.rectTransform.sizeDelta = Vector2.one * (animando ? medidaMirando : medidaNormal);
        imagen.color = animando ? colorMirando : colorNormal;
    }
}
