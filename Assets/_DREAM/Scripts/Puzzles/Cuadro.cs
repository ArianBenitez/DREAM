using UnityEngine;
using UnityEngine.Events;

// Va en cada cuadro torcido, junto a su Interactable. Cada clic lo gira un poco y, cuando queda recto, ya no se mueve.
// El cuadro se coloca recto en la escena y el script lo tuerce al azar al empezar
public class Cuadro : MonoBehaviour
{
    [Header("Giro")]
    [SerializeField, Tooltip("Grados que gira con cada clic")] private float paso = 15f;
    [SerializeField, Tooltip("Lo torcido que puede empezar, en grados, hacia cualquier lado. Cada partida sale una inclinación al azar, siempre múltiplo del paso")] private float inclinacionMaxima = 60f;

    [Header("Al enderezarlo")]
    [SerializeField, Tooltip("Se le avisa cuando el cuadro queda recto.")] private UnityEvent alEnderezar;

    private Interactable interactable;
    private Quaternion rotacionRecta; // Cómo está colocado en la escena
    private float inclinacion; // Lo torcido que está ahora, de 0 a 360

    public bool Recto => Mathf.Approximately(inclinacion, 0f);

    private void Start()
    {
        interactable = GetComponent<Interactable>();
        rotacionRecta = transform.localRotation;
        Inclinar(InclinacionAlAzar());
    }

    // Se llama desde el On Interact de su Interactable
    public void Girar()
    {
        if (Recto) return;

        Inclinar(inclinacion + paso);
        if (Recto) Fijar();
    }

    // Elige cuántos pasos está torcido al empezar (nunca 0, que sería empezar recto) y hacia qué lado
    private float InclinacionAlAzar()
    {
        int pasosMaximos = Mathf.RoundToInt(inclinacionMaxima / paso);
        int pasos = Random.Range(1, pasosMaximos + 1);
        int lado = Random.value < 0.5f ? 1 : -1;
        return pasos * paso * lado;
    }

    // Lo deja torcido esos grados sobre su eje Z. Al pasar de 360 vuelve a 0, así siempre acaba recto
    private void Inclinar(float grados)
    {
        inclinacion = Mathf.Repeat(grados, 360f);
        transform.localRotation = rotacionRecta * Quaternion.Euler(0f, 0f, inclinacion);
    }

    // Ya recto, deja de ser interactuable y avisa
    private void Fijar()
    {
        interactable.enabled = false;
        alEnderezar.Invoke();
    }
}
