using UnityEngine;

// Pulsador manual de alarma: el jugador puede activarlo con E como misión extra.
public class PulsadorAlarma : MonoBehaviour, IInteractuable
{
    [SerializeField] GestorEmergencia gestorEmergencia;
    [SerializeField] Renderer indicadorRenderer;

    bool activado;

    public void Configurar(GestorEmergencia gestor, Renderer indicador = null)
    {
        gestorEmergencia = gestor;
        indicadorRenderer = indicador;
    }

    public string ObtenerTextoPrompt()
    {
        return activado ? "Alarma ya activada" : "Activar pulsador de alarma";
    }

    public void Interactuar(InteractorJugador interactor)
    {
        if (activado) return;
        activado = true;

        if (indicadorRenderer != null)
        {
            indicadorRenderer.material.color = Color.green;
        }

        if (gestorEmergencia != null)
        {
            gestorEmergencia.IniciarEmergencia();
        }

        if (GestorSimulacro.Instancia != null)
        {
            GestorSimulacro.Instancia.CompletarMisionAlarma();
        }
    }
}

