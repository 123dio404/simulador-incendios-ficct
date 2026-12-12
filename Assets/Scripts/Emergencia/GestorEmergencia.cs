using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

// Inicia la emergencia automáticamente tras un tiempo, manualmente desde el pulsador,
// o se puede pausar con la tecla P (Modo Inspección) para recorrer el escenario sin interrupciones.
public class GestorEmergencia : MonoBehaviour
{
    [SerializeField] float segundosAntesDeEmpezar = 18f;
    [SerializeField] UnityEvent alIniciarEmergencia;

    bool yaIniciada;
    bool modoInspeccion;
    float tiempoRestante;

    public bool YaIniciada => yaIniciada;
    public bool EnModoInspeccion => modoInspeccion;
    public float TiempoRestante => tiempoRestante;

    public void Configurar(float segundos, UnityEvent evento = null)
    {
        segundosAntesDeEmpezar = segundos;
        if (evento != null) alIniciarEmergencia = evento;
    }

    void Start()
    {
        tiempoRestante = segundosAntesDeEmpezar;
    }

    void Update()
    {
        if (yaIniciada) return;

        if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
        {
            modoInspeccion = !modoInspeccion;
            if (GestorSimulacro.Instancia != null)
            {
                GestorSimulacro.Instancia.MostrarAviso(
                    modoInspeccion
                        ? "Modo Inspección ACTIVADO: el fuego no iniciará (pulsa [P] para reanudar o [E] en la alarma)."
                        : $"Modo Inspección DESACTIVADO: el incendio inicia en {tiempoRestante:F0}s.");
            }
        }

        if (modoInspeccion) return;

        tiempoRestante -= Time.deltaTime;
        if (tiempoRestante <= 0f)
        {
            IniciarEmergencia();
        }
    }

    public void IniciarEmergencia()
    {
        if (yaIniciada) return;
        yaIniciada = true;
        modoInspeccion = false;

        Debug.Log("¡Empezó la emergencia!");
        alIniciarEmergencia?.Invoke();
    }
}
