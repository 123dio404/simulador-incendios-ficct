using UnityEngine;

// Punto de encuentro en el patio: al entrar el jugador, finaliza el simulacro.
public class ZonaSegura : MonoBehaviour
{
    void OnTriggerEnter(Collider otro)
    {
        if (otro.GetComponent<ControladorPrimeraPersona>() != null)
        {
            if (GestorSimulacro.Instancia != null)
            {
                GestorSimulacro.Instancia.JugadorLlegoAlPuntoEncuentro();
            }
        }
    }
}

