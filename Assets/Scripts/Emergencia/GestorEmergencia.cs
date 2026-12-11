using UnityEngine;
using UnityEngine.Events;

// Inicia la emergencia automáticamente tras un tiempo o manualmente desde el pulsador.
public class GestorEmergencia : MonoBehaviour
{
    [SerializeField] float segundosAntesDeEmpezar = 15f;
    [SerializeField] UnityEvent alIniciarEmergencia;

    bool yaIniciada;

    public bool YaIniciada => yaIniciada;

    public void Configurar(float segundos, UnityEvent evento = null)
    {
        segundosAntesDeEmpezar = segundos;
        if (evento != null) alIniciarEmergencia = evento;
    }

    void Start()
    {
        Invoke(nameof(IniciarEmergencia), segundosAntesDeEmpezar);
    }

    public void IniciarEmergencia()
    {
        if (yaIniciada) return;
        yaIniciada = true;
        CancelInvoke(nameof(IniciarEmergencia));

        Debug.Log("¡Empezó la emergencia!");
        alIniciarEmergencia?.Invoke();
    }
}
