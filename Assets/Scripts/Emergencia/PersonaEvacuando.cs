using UnityEngine;
using UnityEngine.AI;

// Controla a las personas normales en el edificio:
// - Antes de la alarma: caminan por pasillos y aulas (actividad propia).
// - Al sonar la alarma: evacúan hacia el punto de encuentro con velocidades y rutas variadas.
// - Si es desorientada: se queda quieta hasta que el jugador la guía con la tecla E.
[RequireComponent(typeof(NavMeshAgent))]
public class PersonaEvacuando : MonoBehaviour, IInteractuable
{
    [Header("Destinos")]
    [SerializeField] Transform puntoEncuentro;
    [SerializeField] Transform puntoIntermedio;
    [SerializeField] Transform[] puntosActividad;

    [Header("Comportamiento")]
    [SerializeField] bool esDesorientada;
    [SerializeField] float velocidadNormal = 1.6f;
    [SerializeField] float velocidadEvacuacion = 3.6f;
    [SerializeField] float pausaEntrePuntos = 1.5f;

    [Header("Animación de paso")]
    [SerializeField] Transform cuerpo;
    [SerializeField] float alturaRebote = 0.12f;
    [SerializeField] float pasosPorSegundo = 3f;

    NavMeshAgent agente;
    Vector3 posicionCuerpo;
    int indiceActividad;
    float temporizadorPausa;
    bool enEmergencia;
    bool guiada;
    bool yendoAIntermedio;
    bool llegoAlPunto;

    public void Configurar(Transform encuentro, Transform intermedio, Transform[] actividad, bool desorientada, float velNormal, float velEvac, Transform cuerpoTransform)
    {
        puntoEncuentro = encuentro;
        puntoIntermedio = intermedio;
        puntosActividad = actividad;
        esDesorientada = desorientada;
        velocidadNormal = velNormal;
        velocidadEvacuacion = velEvac;
        if (cuerpoTransform != null) cuerpo = cuerpoTransform;
    }

    void Awake()
    {
        agente = GetComponent<NavMeshAgent>();
        if (cuerpo == null && transform.childCount > 0) cuerpo = transform.GetChild(0);
        if (cuerpo != null) posicionCuerpo = cuerpo.localPosition;
    }

    void Start()
    {
        if (agente != null && agente.isOnNavMesh)
        {
            if (esDesorientada)
            {
                agente.isStopped = true;
                agente.speed = 0f;
            }
            else
            {
                agente.speed = velocidadNormal;
                IrASiguienteActividad();
            }
        }
    }

    public void Evacuar()
    {
        enEmergencia = true;
        if (agente == null || !agente.isOnNavMesh) return;

        if (esDesorientada && !guiada)
        {
            agente.isStopped = true;
            agente.ResetPath();
            agente.speed = 0f;
            return;
        }

        agente.isStopped = false;
        agente.speed = velocidadEvacuacion;
        if (puntoIntermedio != null)
        {
            yendoAIntermedio = true;
            agente.SetDestination(puntoIntermedio.position);
        }
        else if (puntoEncuentro != null)
        {
            agente.SetDestination(puntoEncuentro.position);
        }
    }

    public string ObtenerTextoPrompt()
    {
        if (esDesorientada && !guiada)
        {
            return enEmergencia ? "Guiar persona desorientada hacia la salida" : "Persona desorientada (espera la alarma para guiarla)";
        }
        return string.Empty;
    }

    public void Interactuar(InteractorJugador interactor)
    {
        if (!enEmergencia || !esDesorientada || guiada) return;

        guiada = true;
        yendoAIntermedio = false;
        if (agente != null && agente.isOnNavMesh && puntoEncuentro != null)
        {
            agente.isStopped = false;
            agente.speed = velocidadEvacuacion;
            agente.SetDestination(puntoEncuentro.position);
        }

        if (GestorSimulacro.Instancia != null)
        {
            GestorSimulacro.Instancia.RegistrarPersonaGuiada();
            GestorSimulacro.Instancia.MostrarAviso("¡Guiaste a la persona desorientada hacia la salida!");
        }
    }

    void IrASiguienteActividad()
    {
        if (puntosActividad == null || puntosActividad.Length == 0 || !agente.isOnNavMesh) return;
        Transform destino = puntosActividad[indiceActividad];
        indiceActividad = (indiceActividad + 1) % puntosActividad.Length;
        if (destino != null)
        {
            agente.SetDestination(destino.position);
        }
    }

    void Update()
    {
        if (agente != null && agente.isOnNavMesh)
        {
            if (!enEmergencia)
            {
                if (!agente.pathPending && agente.remainingDistance <= agente.stoppingDistance + 0.25f)
                {
                    temporizadorPausa += Time.deltaTime;
                    if (temporizadorPausa >= pausaEntrePuntos)
                    {
                        temporizadorPausa = 0f;
                        IrASiguienteActividad();
                    }
                }
            }
            else if (esDesorientada && !guiada)
            {
                // Gira levemente confundida hasta que el jugador la guía.
                transform.Rotate(0f, 35f * Time.deltaTime, 0f);
            }
            else if (yendoAIntermedio && puntoEncuentro != null)
            {
                if (!agente.pathPending && agente.remainingDistance <= agente.stoppingDistance + 0.6f)
                {
                    yendoAIntermedio = false;
                    agente.SetDestination(puntoEncuentro.position);
                }
            }
            else if (!llegoAlPunto && puntoEncuentro != null)
            {
                if (Vector3.Distance(transform.position, puntoEncuentro.position) <= 4.5f)
                {
                    llegoAlPunto = true;
                }
            }
        }

        if (cuerpo != null && agente != null && agente.speed > 0.01f)
        {
            float rapidez = agente.velocity.magnitude / agente.speed;
            float rebote = Mathf.Abs(Mathf.Sin(Time.time * pasosPorSegundo * Mathf.PI)) * alturaRebote * rapidez;
            cuerpo.localPosition = posicionCuerpo + Vector3.up * rebote;
        }
    }
}
