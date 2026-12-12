using UnityEngine;

// Un foco de fuego. Puede ser pequeño (apagable con extintor) o grande (no apagable).
// Crece con el tiempo si está encendido y quema al jugador que entra en su zona.
public class Fuego : MonoBehaviour
{
    [Header("Partes del fuego")]
    [SerializeField] ParticleSystem llamas;
    [SerializeField] ParticleSystem humo;
    [SerializeField] Light luz;
    [SerializeField] AudioSource sonido;

    [Header("Propiedades del fuego")]
    [SerializeField] bool esPequeno = true;
    [SerializeField] float saludFuego = 100f;
    [SerializeField] float escalaMaxima = 1.35f;

    [Header("Luz")]
    [SerializeField] float intensidadLuz = 3f;
    [SerializeField] float velocidadParpadeo = 8f;

    bool encendido;
    bool apagado;
    float saludActual;
    Vector3 escalaInicial;
    SaludJugador jugadorDentro;

    public bool EstaEncendido => encendido;
    public bool EsPequeno => esPequeno;

    public void Configurar(bool pequeno, float saludInicial = 100f)
    {
        esPequeno = pequeno;
        saludFuego = saludInicial;
        saludActual = saludInicial;
    }

    void Awake()
    {
        escalaInicial = transform.localScale;
        saludActual = saludFuego;
        if (luz != null) luz.enabled = false;
        if (llamas != null) llamas.Stop();
        if (humo != null) humo.Stop();
        if (sonido != null) sonido.Stop();
    }

    public void Encender()
    {
        if (apagado) return;
        encendido = true;
        if (llamas != null) llamas.Play();
        if (humo != null) humo.Play();
        if (luz != null) luz.enabled = true;
        if (sonido != null) sonido.Play();
    }

    public void Apagar()
    {
        encendido = false;
        apagado = true;
        jugadorDentro = null;
        if (llamas != null) llamas.Stop();
        if (humo != null) humo.Stop();
        if (luz != null) luz.enabled = false;
        if (sonido != null) sonido.Stop();

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;
    }

    // Devuelve true si se pudo apagar o reducir, false si es un fuego grande no apagable.
    public bool RecibirExtintor(float cantidad)
    {
        if (!encendido) return true;
        if (!esPequeno) return false;

        saludActual -= cantidad;
        float factor = Mathf.Clamp(saludActual / saludFuego, 0.25f, 1f);
        transform.localScale = escalaInicial * factor;

        if (saludActual <= 0f)
        {
            Apagar();
            if (GestorSimulacro.Instancia != null)
            {
                GestorSimulacro.Instancia.RegistrarFuegoApagado();
            }
        }
        return true;
    }

    public void Crecer(float incrementoEscala)
    {
        if (!encendido) return;
        float nuevoFactor = Mathf.Min(transform.localScale.x / escalaInicial.x + incrementoEscala, escalaMaxima);
        transform.localScale = escalaInicial * nuevoFactor;
    }

    void Update()
    {
        if (!encendido) return;

        if (luz != null)
        {
            float ruido = Mathf.PerlinNoise(Time.time * velocidadParpadeo, 0f);
            luz.intensity = intensidadLuz * (0.6f + 0.4f * ruido);
        }

        if (jugadorDentro != null)
        {
            jugadorDentro.Prender();
        }
    }

    void OnTriggerEnter(Collider otro)
    {
        if (!encendido) return;
        SaludJugador salud = otro.GetComponent<SaludJugador>();
        if (salud != null)
        {
            jugadorDentro = salud;
        }
    }

    void OnTriggerExit(Collider otro)
    {
        if (otro.GetComponent<SaludJugador>() != null)
        {
            jugadorDentro = null;
        }
    }
}
