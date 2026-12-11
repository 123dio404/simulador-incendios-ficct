using UnityEngine;
using UnityEngine.AI;

// Bloquea una salida o pasillo durante la emergencia usando NavMeshObstacle con carve = true
// para que las personas recalculen su ruta hacia otra salida.
[RequireComponent(typeof(NavMeshObstacle))]
public class RutaBloqueada : MonoBehaviour
{
    [SerializeField] GameObject visualBloqueo;
    [SerializeField] Fuego fuegoBloqueo;
    [SerializeField] SenalSalida senalAsociada;

    NavMeshObstacle obstaculo;
    bool bloqueada;

    public void Configurar(GameObject visual, Fuego fuego, SenalSalida senal)
    {
        visualBloqueo = visual;
        fuegoBloqueo = fuego;
        senalAsociada = senal;
    }

    void Awake()
    {
        obstaculo = GetComponent<NavMeshObstacle>();
        obstaculo.carving = true;
        obstaculo.enabled = false;
        if (visualBloqueo != null) visualBloqueo.SetActive(false);
    }

    public void ActivarBloqueo()
    {
        if (bloqueada) return;
        bloqueada = true;

        obstaculo.carving = true;
        obstaculo.enabled = true;

        if (visualBloqueo != null) visualBloqueo.SetActive(true);
        if (fuegoBloqueo != null) fuegoBloqueo.Encender();
        if (senalAsociada != null) senalAsociada.EstablecerEstado(SenalSalida.EstadoSenal.Bloqueada);

        if (GestorSimulacro.Instancia != null)
        {
            GestorSimulacro.Instancia.MostrarAviso("¡Ruta principal bloqueada por derrumbe/fuego! Usa la salida alternativa.");
        }
    }
}

