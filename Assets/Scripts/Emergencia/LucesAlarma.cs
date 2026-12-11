using UnityEngine;

// Al iniciar la emergencia corta las luces normales y enciende solo las luces de emergencia.
public class LucesAlarma : MonoBehaviour
{
    [SerializeField] Light[] luces;
    [SerializeField] Light[] lucesNormales;
    [SerializeField] Light sol;
    [SerializeField] float intensidadMaxima = 4f;
    [SerializeField] float velocidad = 2f;
    [SerializeField] float intendidadSolEmergencia = 0.25f;
    [SerializeField] float intensidadCieloEmergencia = 0.2f;

    bool activas;

    public void Configurar(Light[] lucesEmergencia, Light[] normales, Light luzSol)
    {
        luces = lucesEmergencia;
        lucesNormales = normales;
        sol = luzSol;
    }

    void Awake()
    {
        if (luces != null)
        {
            foreach (Light luz in luces)
            {
                if (luz != null) luz.enabled = false;
            }
        }
    }

    public void Activar()
    {
        activas = true;
        if (sol != null) sol.intensity = intendidadSolEmergencia;

        RenderSettings.ambientIntensity = intensidadCieloEmergencia;
        DynamicGI.UpdateEnvironment();

        // Corta las luces normales del edificio.
        if (lucesNormales != null)
        {
            foreach (Light luz in lucesNormales)
            {
                if (luz != null) luz.enabled = false;
            }
        }

        // Enciende las luces de emergencia.
        if (luces != null)
        {
            foreach (Light luz in luces)
            {
                if (luz != null) luz.enabled = true;
            }
        }
    }

    void Update()
    {
        if (!activas || luces == null) return;

        float latido = Mathf.PingPong(Time.time * velocidad, 1f);
        foreach (Light luz in luces)
        {
            if (luz != null) luz.intensity = latido * intensidadMaxima;
        }
    }
}
