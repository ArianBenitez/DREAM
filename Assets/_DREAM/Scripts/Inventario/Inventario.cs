using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

// Va en el HUD. Guarda las herramientas que puede llevar el jugador y pinta la rueda del inventario como la rueda de un teléfono
// antiguo.
// Con Q o la rueda del ratón, el inventario gira para pasar a la siguiente.
public class Inventario : MonoBehaviour
{
    private PlayerMovement jugador;      // Si está apagado hay una interfaz abierta y la Q no funciona

    [Space(5), Header("Referencias"), Space(3)]
    [SerializeField] private GameObject rueda;            // La rueda que representa el inventario
    [SerializeField] private RectTransform casillas;      // Guarda las copias de las casillas
    [SerializeField] private RectTransform casillaBase;   // La casilla que contiene cada objeto en el inventario, se copia para cada objeto
    [SerializeField] private Image icono;                 // El icono grande del centro que representa el objeto seleccionado

    [Space(5), Header("Parámetros"), Space(3)]
    [SerializeField] private float radio = 0.385f;        // Distancia de cada casilla al centro del inventario
    [SerializeField] private float anchoCasilla = 0.179f; // Ancho de la casilla
    [SerializeField] private float anguloTope = 140f;     // Dónde está el tope, en grados desde arriba
    [SerializeField, Tooltip("Número máx de objetos en el inventario")] private int maximo = 6;              // número máx de objetos en el inventario
    [SerializeField] private float duracionGiro = 0.35f;  // Segundos que tarda cada giro 
    [FormerlySerializedAs("crv")]
    [SerializeField] private AnimationCurve curvaGiro;    // Cuánto ha avanzado el giro (0 a 1) según el tiempo (0 a 1)
    [SerializeField, Tooltip("Segundos mínimos entre dos cambios con la rueda del ratón")] private float esperaScroll = 0.3f;

    [Space(5), Header("Animación al recoger"), Space(3)]
    [SerializeField, Tooltip("Icono que viaja del centro de la pantalla a su casilla al coger algo. Empieza apagado")] private Image iconoVolando;
    [SerializeField, Tooltip("Desde dónde sale el icono al coger algo")] private RectTransform crosshair;
    [SerializeField, Tooltip("Segundos que tarda el icono en llegar a su casilla")] private float duracionVuelo = 0.4f;
    [SerializeField, Tooltip("Cómo avanza el icono hacia su casilla (0 a 1) según el tiempo (0 a 1). Si pasa de 1, se pasa de la casilla y vuelve")] private AnimationCurve curvaVuelo = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [SerializeField, Tooltip("Tamaño del icono al salir. Al llegar tiene el de la casilla")] private float tamanoSalida = 120f;

    private readonly List<Sprite> herramientas = new List<Sprite>(); // Los iconos de las herramientas que llevamos
    private readonly List<RectTransform> copias = new List<RectTransform>(); // Las casillas de la rueda
    private int activa; // Posición en la lista de la herramienta activa
    private float giro; // Lo girada que está la rueda en ese momento
    private float giroObjetivo; // Lo girada que tiene que acabar
    private float giroInicio; // Desde dónde arranca el giro actual
    private float tiempoGiro = 1f; // Lo que lleva del giro, de 0 a 1. Con 1 el inventario está quieto.
    private float siguienteScroll; // Momento a partir del cual el scroll vuelve a funcionar
    private Image destinoVuelo; // El icono de la casilla a la que va. Null si no hay nada volando
    private float tiempoVuelo = 1f; // Lo que lleva de vuelo, de 0 a 1
    private bool InterfazAbierta => jugador != null && !jugador.enabled;
    private bool Volando => destinoVuelo != null;
    private bool PulsadaQ => Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame;

    private void Start()
    {

        jugador = FindAnyObjectByType<PlayerMovement>();
        casillaBase.gameObject.SetActive(false);
        Pintar();
    }

    private void Update()
    {
        MostrarInventario();
        AvanzarVuelo();
        AvanzarGiro();
        LeerCambioHerramienta();
    }

    public Sprite Activa => herramientas.Count > 0 ? herramientas[activa] : null; // El icono de la herramienta activa, 
                                                                                  // o null si no llevas nada
    
    // La llama Recoger. Devuelve si ha entrado, para que el objeto sepa si desaparecer o no
    public bool Anadir(Sprite sprite)
    {
        if (herramientas.Count >= maximo) return false;
        herramientas.Add(sprite);
        activa = herramientas.Count - 1; // La recién cogida pasa a ser la activa
        Pintar();
        EmpezarVuelo();
        return true;
    }

    // Quita la herramienta activa, por ejemplo los cables al usarlos
    public void GastarActiva()
    {
        if (herramientas.Count == 0) return;
        herramientas.RemoveAt(activa);
        // Pasa a activa la que ocupa ahora su sitio. Si era la última de la lista, la anterior
        if (activa >= herramientas.Count) activa = Mathf.Max(herramientas.Count - 1, 0);
        Pintar();
    }

    // Rehace las casillas según lo que lleva el jugador equipado
    // Se llama al empezar, al coger algo
    private void Pintar()
    {
        TerminarVuelo(); // Si había un icono volando lo deja en su sitio, antes de borrar su casilla
        // 1. Borrar las casillas de antes (es más fácil rehacerlas que ir cambiándolas sueltas)
        foreach (RectTransform c in copias) Destroy(c.gameObject);
        copias.Clear();

        // 2. Si no llevamos nada, esconder el inventario y salir
        int n = herramientas.Count;
        MostrarInventario();
        if (n == 0) return;

        // 3. Hacer una casilla por objeto, del tamaño que toca según la rueda
        float ancho = casillas.rect.width * anchoCasilla;
        for (int i = 0; i < n; i++)
        {
            RectTransform c = Instantiate(casillaBase, casillas);
            c.gameObject.SetActive(true);  // La rueda base está apagado, así que la copia también
            c.sizeDelta = new Vector2(ancho, ancho);
            c.GetChild(0).GetComponent<Image>().sprite = herramientas[i];
            copias.Add(c);
        }

        // 4. Girar la rueda de golpe hasta dejar la activa debajo del tope
        giroObjetivo = 360f / n * activa;
        giro = giroObjetivo;
        tiempoGiro = 1f; // Colocada de golpe, no hay giro pendiente
        Colocar();

        // 5. Poner en el centro el icono de la herramienta activa
        icono.sprite = herramientas[activa];
    }

    // Pone a cada casilla en su punto del círculo según lo girada que esté la rueda
    private void Colocar ()
    {
        int n = copias.Count;
        float r = casillas.rect.width * radio;
        for (int i = 0; i < n; i++)
        {
            // Empieza en el tope, cada casilla va un trozo de vuelta más atrás y el giro las mueve a todas
            float angulo = (anguloTope - 360f / n * i + giro) * Mathf.Deg2Rad;
            // Con el ángulo medido desde arriba, el seno da lo que va a la derecha y el coseno lo que sube
            copias[i].anchoredPosition = new Vector2(Mathf.Sin(angulo) * r, Mathf.Cos(angulo) * r);
        }
    }

    // Mientras el giro no ha terminado, mueve la rueda un frame hacia su posición final
    private void AvanzarGiro()
    {
        if (tiempoGiro >= 1f) return;

        tiempoGiro = Mathf.Min(tiempoGiro + Time.deltaTime / duracionGiro, 1f);
        float avance = LeerCurva(curvaGiro, tiempoGiro);
        giro = Mathf.LerpUnclamped(giroInicio, giroObjetivo, avance); // Unclamped deja pasarse un poco de 1, para el rebote
        Colocar();
    }

    // Con una interfaz abierta (el jugador bloqueado) el inventario se esconde
    private void MostrarInventario()
    {
        rueda.SetActive(herramientas.Count > 0 && !InterfazAbierta);
    }

    // Pasa a la herramienta siguiente o a la anterior
    private void Cambiar(int paso)
    {
        int n = herramientas.Count;
        activa = (activa + paso + n) % n; // El + n evita un número negativo al volver atrás desde la posición 0
        giroInicio = giro; // Sale desde donde esté, aunque el giro anterior no haya acabado
        giroObjetivo += 360f / n * paso; // Hacia delante suma y hacia atrás resta, así gira hacia el lado que toca
        tiempoGiro = 0f;
        icono.sprite = herramientas[activa];
    }

    // La Q o la rueda del ratón cambian de herramienta, salvo con una interfaz abierta o sin nada a lo que cambiar
    private void LeerCambioHerramienta()
    {
        if (herramientas.Count < 2 || InterfazAbierta) return;

        if (PulsadaQ) Cambiar(1);

        int paso = LeerScroll();
        if (paso != 0) Cambiar(paso); 
    }

    // Devuelve 1 con la rueda hacia abajo (la siguiente), -1 hacia arriba (la anterior) y 0 si no se mueve o aún no ha pasado el cooldown. 
    // Al moverse, empieza el cooldown
    private int LeerScroll()
    {
        if (Mouse.current == null || Time.time < siguienteScroll) return 0;

        float scroll = Mouse.current.scroll.ReadValue().y;
        if (scroll == 0f) return 0;

        siguienteScroll = Time.time + esperaScroll;
        return scroll < 0f ? 1 : -1;
    }

    // Al coger algo, su icono sale del punto de mira y viaja hasta su casilla
    private void EmpezarVuelo()
    {
        if (iconoVolando == null || crosshair == null) return;
        destinoVuelo = IconoDeCasilla(copias[activa]);
        MostrarIconoNuevo(false);
        iconoVolando.sprite = herramientas[activa];
        iconoVolando.gameObject.SetActive(true);
        tiempoVuelo = 0f;
        ColocarIconoVolando(0f); // Lo pone ya en el punto de mira, para que no se vea un frame en otro sitio
    }

    // Mueve el icono un frame hacia su casilla y, al llegar, termina la animación
    private void AvanzarVuelo()
    {
        if (!Volando) return;

        tiempoVuelo = Mathf.Min(tiempoVuelo + Time.deltaTime / duracionVuelo, 1f);
        ColocarIconoVolando(LeerCurva(curvaVuelo, tiempoVuelo));
        if (tiempoVuelo >= 1f) TerminarVuelo();
    }

    // Deja el icono en su casilla. Apaga el que vuela y enseña los de la rueda
    private void TerminarVuelo()
    {
        if (!Volando) return;

        MostrarIconoNuevo(true);
        iconoVolando.gameObject.SetActive(false);
        destinoVuelo = null;
    }

    // Pone el icono entre el punto de mira (0) y su casilla (1), con el tamaño que toca en ese punto
    private void ColocarIconoVolando(float avance)
    {
        RectTransform destino = destinoVuelo.rectTransform;
        iconoVolando.rectTransform.position = Vector3.LerpUnclamped(crosshair.position, destino.position, avance);
        float tamano = Mathf.LerpUnclamped(tamanoSalida, destino.rect.width, avance);
        iconoVolando.rectTransform.sizeDelta = new Vector2(tamano, tamano);
    }

    // Mientras vuela, la casilla nueva y el icono del centro se esconden. Al llegar se enseñan
    private void MostrarIconoNuevo(bool visible)
    {
        destinoVuelo.enabled = visible;
        icono.enabled = visible;
    }

    // El icono va en el primer hijo de cada casilla
    private Image IconoDeCasilla(RectTransform casilla)
    {
        return casilla.GetChild(0).GetComponent<Image>();
    }

    // Lo que ha avanzado una animación según su curva. Con la curva vacía avanza igual todo el rato
    private float LeerCurva(AnimationCurve curva, float tiempo)
    {
        return curva.length > 0 ? curva.Evaluate(tiempo) : tiempo;
    }
}