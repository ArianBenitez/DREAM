using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Va en el montón de pistas del buzón, junto a VistaCercana. Con el montón en la mano, un clic pasa la primera pista al final
// ESC devuelve el montón al buzón
public class VistaPistas : MonoBehaviour
{
    [Header("Pistas")]
    [SerializeField, Tooltip("Las pistas del montón")] private SpriteRenderer[] pistas;
    [SerializeField, Tooltip("Metros entre una pista y la siguiente")] private float separacion = 0.002f;

    [Header("Pasar")]
    [SerializeField, Tooltip("Metros que sale la pista hacia el lado antes de ir al final")] private float salida = 0.3f;
    [SerializeField, Tooltip("Grados que se inclina al salir")] private float giro = -8f;
    [SerializeField, Tooltip("Segundos que tarda en pasar")] private float duracion = 0.5f;

    private VistaCercana vista;
    private int primera;        // La pista que está delante
    private int enMovimiento;   // La que está pasando al final
    private float avance = 1f;  // Lo que lleva de paso, de 0 a 1. Con 1 todo está quieto
    
    private bool Pasando => avance < 1f;
    private float Fuera => Mathf.SmoothStep(0f, 1f, Mathf.PingPong(avance * 2f, 1f)); // La primera mitad sale y la segunda vuelve

    private void Awake()
    {
        vista = GetComponent<VistaCercana>();
        Colocar();
    }

    private void Update()
    {
        if (Pasando) Avanzar();
        if (!vista.Mirando) return;
        if (Keyboard.current.escapeKey.wasPressedThisFrame) vista.Volver();
        else if (Mouse.current.leftButton.wasPressedThisFrame && !Pasando) PasarPista();
    }

    private void PasarPista()
    {
        enMovimiento = primera;
        avance = 0f;
    }

    // A mitad de camino, con la pista ya fuera del montón, la siguiente queda delante
    private void Avanzar()
    {
        avance = Mathf.MoveTowards(avance, 1f, Time.deltaTime / duracion);
        if (avance >= 0.5f && primera == enMovimiento) primera = (primera + 1) % pistas.Length;
        Colocar();
    }

    // Pone cada pista en su puesto del montón. La que está pasando, además, se aparta hacia el lado
    private void Colocar()
    {
        for (int i = 0; i < pistas.Length; i++)
        {
            int puesto = (i - primera + pistas.Length) % pistas.Length; // 0 es la de delante
            float apartada = Pasando && i == enMovimiento ? Fuera : 0f;

            pistas[i].transform.localPosition = new Vector3(salida * apartada, 0f, separacion * puesto);
            pistas[i].transform.localRotation = Quaternion.Euler(0f, 0f, giro * apartada);
            pistas[i].sortingOrder = pistas.Length - puesto; // La de delante se dibuja encima
        }
    }
}
