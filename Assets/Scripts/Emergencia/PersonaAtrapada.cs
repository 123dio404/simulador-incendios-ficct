using UnityEngine;
using UnityEngine.AI;

// Persona atrapada o herida: espera en un aula/piso hasta que el jugador la rescata con E.
// Luego sigue al jugador hasta llegar al punto de encuentro.
[RequireComponent(typeof(NavMeshAgent))]
public class PersonaAtrapada : MonoBehaviour, IInteractuable
{
    [SerializeField] Transform puntoEncuentro;
    [SerializeField] Transform cuerpo;
    [SerializeField] float velocidadSeguimiento = 5.8f;
    [SerializeField] float distanciaSeguridad = 9.0f;
    [SerializeField] string nombreRol = "persona atrapada";

    NavMeshAgent agente;
    Transform jugador;
    bool rescatada;
    bool aSalvo;
    Vector3 posicionCuerpo;

    public bool EstaRescatada => rescatada;
    public bool EstaASalvo => aSalvo;

    public void MarcarASalvo()
    {
        if (aSalvo) return;
        aSalvo = true;
        if (agente != null && agente.isOnNavMesh && puntoEncuentro != null)
        {
            agente.SetDestination(puntoEncuentro.position);
        }
        if (GestorSimulacro.Instancia != null)
        {
            GestorSimulacro.Instancia.RegistrarPersonaSalvada(nombreRol);
        }
    }

    public void Configurar(Transform encuentro, Transform cuerpoTransform, string rol = "persona atrapada")
    {
        puntoEncuentro = encuentro;
        cuerpo = cuerpoTransform;
        nombreRol = rol;
    }

    void Awake()
    {
        agente = GetComponent<NavMeshAgent>();
        if (cuerpo == null && transform.childCount > 0) cuerpo = transform.GetChild(0);
        if (cuerpo != null)
        {
            posicionCuerpo = cuerpo.localPosition;
            // Postura inicial caída/sentada para distinguirla visualmente.
            cuerpo.localRotation = Quaternion.Euler(70f, 0f, 0f);
        }
        if (agente != null) agente.enabled = false;
    }

    public string ObtenerTextoPrompt()
    {
        return rescatada ? string.Empty : $"Ayudar y rescatar a {nombreRol}";
    }

    public void Interactuar(InteractorJugador interactor)
    {
        if (rescatada) return;

        rescatada = true;
        jugador = interactor.transform;

        if (cuerpo != null)
        {
            cuerpo.localRotation = Quaternion.identity;
        }

        if (agente != null)
        {
            agente.enabled = true;
            agente.speed = velocidadSeguimiento;
            agente.stoppingDistance = 1.8f;
        }

        if (GestorSimulacro.Instancia != null)
        {
            GestorSimulacro.Instancia.MostrarAviso("¡Persona rescatada! Llévala hasta el punto de encuentro en el patio.");
        }
    }

    void Update()
    {
        if (!rescatada || aSalvo || agente == null || !agente.isOnNavMesh) return;

        if (puntoEncuentro != null && Vector3.Distance(transform.position, puntoEncuentro.position) <= distanciaSeguridad)
        {
            MarcarASalvo();
            return;
        }

        if (jugador != null)
        {
            agente.SetDestination(jugador.position);
        }

        if (cuerpo != null && agente.speed > 0.01f)
        {
            float rapidez = agente.velocity.magnitude / agente.speed;
            float rebote = Mathf.Abs(Mathf.Sin(Time.time * 3f * Mathf.PI)) * 0.1f * rapidez;
            cuerpo.localPosition = posicionCuerpo + Vector3.up * rebote;
        }
    }
}

