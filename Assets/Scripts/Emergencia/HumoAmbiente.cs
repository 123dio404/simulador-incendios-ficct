using UnityEngine;

public class HumoAmbiente : MonoBehaviour
{
    [SerializeField] Color colorHumo = new Color(0.35f, 0.35f, 0.35f);
    [SerializeField] float densidadMaxima = 0.045f;
    [SerializeField] float segundosHastaMaximo = 60f;
    [SerializeField] float umbralDano = 0.032f;
    [SerializeField] SaludJugador saludJugador;

    bool activo;

    public void ConfigurarSalud(SaludJugador salud)
    {
        saludJugador = salud;
    }

    public void Activar()
    {
        activo = true;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = colorHumo;
        RenderSettings.fogDensity = 0f;
    }

    void Update()
    {
        if (!activo) return;

        float paso = densidadMaxima / segundosHastaMaximo * Time.deltaTime;
        RenderSettings.fogDensity = Mathf.MoveTowards(RenderSettings.fogDensity, densidadMaxima, paso);

        if (saludJugador != null && RenderSettings.fogDensity >= umbralDano)
        {
            float factor = Mathf.InverseLerp(umbralDano, densidadMaxima, RenderSettings.fogDensity);
            saludJugador.RespirarHumo(0.35f + 0.65f * factor);
        }
    }
}
