using UnityEngine;
using UnityEngine.Events;

// Va en un objeto vacío de la escena. Cuando todos sus cuadros están rectos, se resuelve
public class PuzleCuadros : MonoBehaviour
{
    [Header("Cuadros")]
    [SerializeField, Tooltip("Los cuadros torcidos que hay que enderezar")] private Cuadro[] cuadros;

    [Header("Al resolverlo")]
    [SerializeField, Tooltip("Lo que pasa cuando todos están rectos, por ejemplo abrir la puerta de la habitación")] private UnityEvent alResolver;

    // La llama cada cuadro al quedar recto
    public void Comprobar()
    {
        if (TodosRectos()) alResolver.Invoke();
    }

    // Mira si ya no queda ningún cuadro torcido
    private bool TodosRectos()
    {
        foreach (Cuadro cuadro in cuadros)
        {
            if (!cuadro.Recto) return false;
        }
        return true;
    }
}
