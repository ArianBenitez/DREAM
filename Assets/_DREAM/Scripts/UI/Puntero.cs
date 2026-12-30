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
    [SerializeField, Tooltip("El dibujo del puntero")] private Sprite spriteMirando;
    [SerializeField, Tooltip("Lo que mide el puntero, en píxeles")] private float medidaMirando = 20f;
    [SerializeField, Tooltip("El color del puntero")] private Color colorMirando = Color.white;

    private static Puntero actual; // El de la escena actual, para poder llamarlo desde cualquier script
    private Image imagen;

    private void Awake()
    {
        actual = this;
        imagen = GetComponent<Image>();
        Cambiar(false);
    }

    // La llama PlayerInteraction cuando el jugador empieza o deja de mirar algo interactuable
    public static void Resaltar(bool mirando)
    {
        if (actual != null) actual.Cambiar(mirando); // En las escenas sin este puntero no pasa nada
    }

    private void Cambiar(bool mirando)
    {
        imagen.sprite = mirando ? spriteMirando : spriteNormal;
        imagen.rectTransform.sizeDelta = Vector2.one * (mirando ? medidaMirando : medidaNormal);
        imagen.color = mirando ? colorMirando : colorNormal;
    }
}
