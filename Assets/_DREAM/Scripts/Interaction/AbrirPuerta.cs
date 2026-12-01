using UnityEngine;

// Va en la bisagra de una puerta. Al llamar a Abrir, la gira hasta el ángulo indicado con una animación suave y, 
// pasado un rato, la vuelve a cerrar
public class AbrirPuerta : MonoBehaviour
{
    [SerializeField] private float angulo = 90f;  // Cuánto se abre, en grados. En negativo abre hacia el otro lado
    [SerializeField] private float duracion = 1f; // Segundos que tarda en abrirse 
    [SerializeField] private float cerrar = 2f;   // Segundos abierta antes de cerrarse sola. Con 0 se queda abierta
    [SerializeField] private AnimationCurve curva = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f); // Arranca y frena suave

    private Quaternion cerrada; // Rotación con la puerta cerrada
    private Quaternion abierta; // Rotación con la puerta abierta
    private Quaternion desde;   // Dónde empieza la animación actual
    private Quaternion hasta;   // Dónde acaba la animación actual
    private float tiempo = 1f;  // Lo que lleva de la animación, de 0 a 1. Con 1 está quieta
    private float espera;       // Lo que le queda abierta antes de cerrarse

    private void Awake()
    {
        cerrada = transform.localRotation;
        abierta = cerrada * Quaternion.Euler(0f, angulo, 0f); // Gira sobre su eje Y, el de la bisagra
    }

    // Se llama desde el Al Usar de UsaHerramienta o, si la puerta no pide nada, desde el On Interact
    public void Abrir()
    {
        Mover(abierta);
        espera = cerrar;
    }

    private void Update()
    {
        // Primero termina la animación que esté haciendo
        if (tiempo < 1f)
        {
            tiempo = Mathf.Min(tiempo + Time.deltaTime / duracion, 1f);
            transform.localRotation = Quaternion.SlerpUnclamped(desde, hasta, curva.Evaluate(tiempo));
            return;
        }

        // Ya abierta, cuenta el tiempo y se cierra
        if (espera > 0f)
        {
            espera -= Time.deltaTime;
            if (espera <= 0f) Mover(cerrada);
        }
    }

    // Empieza a girar desde donde esté ahora, aunque no haya terminado el giro anterior
    private void Mover(Quaternion destino)
    {
        desde = transform.localRotation;
        hasta = destino;
        tiempo = 0f;
    }
}
