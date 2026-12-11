using UnityEngine;
using UnityEngine.AI;

// Puerta cortafuego interactuable: al cerrarla con E frena el humo y completa la misión extra.
public class PuertaCortafuego : MonoBehaviour, IInteractuable
{
    [SerializeField] Transform hojaPuerta;
    [SerializeField] Vector3 rotacionAbierta = new Vector3(0f, 90f, 0f);
    [SerializeField] Vector3 rotacionCerrada = Vector3.zero;
    [SerializeField] PropagadorIncendio propagador;
    [SerializeField] ZonaHumo[] humosFrenados;
    [SerializeField] NavMeshObstacle obstaculo;

    bool cerrada;

    public void Configurar(Transform hoja, PropagadorIncendio prop, ZonaHumo[] humos)
    {
        hojaPuerta = hoja;
        propagador = prop;
        humosFrenados = humos;
        if (hojaPuerta != null) hojaPuerta.localEulerAngles = rotacionAbierta;
    }

    public string ObtenerTextoPrompt()
    {
        return cerrada ? "Puerta cortafuego cerrada" : "Cerrar puerta cortafuego para frenar el humo";
    }

    public void Interactuar(InteractorJugador interactor)
    {
        if (cerrada) return;
        cerrada = true;

        if (hojaPuerta != null)
        {
            hojaPuerta.localEulerAngles = rotacionCerrada;
        }

        if (obstaculo != null)
        {
            obstaculo.carving = true;
            obstaculo.enabled = true;
        }

        if (propagador != null)
        {
            propagador.FrenarPropagacionPorPuerta();
        }

        if (humosFrenados != null)
        {
            foreach (ZonaHumo zh in humosFrenados)
            {
                if (zh != null) zh.Desactivar();
            }
        }

        if (GestorSimulacro.Instancia != null)
        {
            GestorSimulacro.Instancia.CompletarMisionPuerta();
        }
    }
}

