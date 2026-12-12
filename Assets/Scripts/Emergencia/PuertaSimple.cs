using UnityEngine;

// Puerta de aula interactuable con la tecla E (se abre y cierra girando sobre su bisagra).
public class PuertaSimple : MonoBehaviour, IInteractuable
{
    [SerializeField] Transform bisagra;
    [SerializeField] Vector3 rotacionCerrada = Vector3.zero;
    [SerializeField] Vector3 rotacionAbierta = new Vector3(0f, 90f, 0f);
    [SerializeField] bool abierta;

    public void Configurar(Transform pivote, bool iniciarAbierta = false, float anguloAbierta = 90f)
    {
        bisagra = pivote;
        abierta = iniciarAbierta;
        rotacionAbierta = new Vector3(0f, anguloAbierta, 0f);
        if (bisagra != null)
        {
            bisagra.localEulerAngles = abierta ? rotacionAbierta : rotacionCerrada;
        }
    }

    public string ObtenerTextoPrompt()
    {
        return abierta ? "Cerrar puerta" : "Abrir puerta";
    }

    public void Interactuar(InteractorJugador interactor)
    {
        abierta = !abierta;
        if (bisagra != null)
        {
            bisagra.localEulerAngles = abierta ? rotacionAbierta : rotacionCerrada;
        }
    }
}

