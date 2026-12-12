using UnityEngine;

// Controla las señales de salida (Shader Graph / material URP) según el estado:
// Normal (verde fijo), Emergencia (amarillo/verde parpadeando) o Bloqueada (rojo parpadeando).
public class SenalSalida : MonoBehaviour
{
    public enum EstadoSenal
    {
        Normal = 0,
        Emergencia = 1,
        Bloqueada = 2
    }

    [SerializeField] Renderer objetivoRenderer;
    [SerializeField] Color colorNormal = new Color(0.1f, 0.85f, 0.25f);
    [SerializeField] Color colorEmergencia = new Color(1f, 0.75f, 0.1f);
    [SerializeField] Color colorBloqueada = new Color(0.95f, 0.1f, 0.1f);

    static readonly int PropColorEstado = Shader.PropertyToID("_ColorEstado");
    static readonly int PropParpadeo = Shader.PropertyToID("_Parpadeo");
    static readonly int PropBaseColor = Shader.PropertyToID("_BaseColor");
    static readonly int PropEmissionColor = Shader.PropertyToID("_EmissionColor");

    EstadoSenal estadoActual = EstadoSenal.Normal;
    MaterialPropertyBlock bloque;

    void Awake()
    {
        if (objetivoRenderer == null) objetivoRenderer = GetComponent<Renderer>();
        bloque = new MaterialPropertyBlock();
        AplicarEstado();
    }

    public void ActivarEmergencia()
    {
        if (estadoActual == EstadoSenal.Bloqueada) return;
        EstablecerEstado(EstadoSenal.Emergencia);
    }

    public void EstablecerEstado(EstadoSenal nuevoEstado)
    {
        estadoActual = nuevoEstado;
        AplicarEstado();
    }

    void Update()
    {
        if (estadoActual != EstadoSenal.Normal)
        {
            AplicarEstado();
        }
    }

    void AplicarEstado()
    {
        if (objetivoRenderer == null) return;
        if (bloque == null) bloque = new MaterialPropertyBlock();

        Color colorBase = estadoActual switch
        {
            EstadoSenal.Emergencia => colorEmergencia,
            EstadoSenal.Bloqueada => colorBloqueada,
            _ => colorNormal
        };

        float parpadeo = estadoActual == EstadoSenal.Normal
            ? 1f
            : 0.25f + 0.75f * Mathf.PingPong(Time.time * (estadoActual == EstadoSenal.Bloqueada ? 5f : 2.5f), 1f);

        objetivoRenderer.GetPropertyBlock(bloque);
        bloque.SetColor(PropColorEstado, colorBase * (parpadeo * 1.6f));
        bloque.SetFloat(PropParpadeo, estadoActual == EstadoSenal.Normal ? 0f : 1f);
        bloque.SetColor(PropBaseColor, colorBase * parpadeo);
        bloque.SetColor(PropEmissionColor, colorBase * (parpadeo * 2f));
        objetivoRenderer.SetPropertyBlock(bloque);
    }
}

