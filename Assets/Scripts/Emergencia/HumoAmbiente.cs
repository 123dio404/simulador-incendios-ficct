using UnityEngine;

public class HumoAmbiente : MonoBehaviour
{
    [SerializeField] Color colorHumo = new Color(0.35f, 0.35f, 0.35f);
    [SerializeField] float densidadMaxima = 0.06f;
    [SerializeField] float segundosHastaMaximo = 30f;
    [SerializeField] float umbralDano = 0.022f;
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
            // Solo aplica daño leve dentro del edificio (en el patio al aire libre no quita vida)
            Vector3 pos = saludJugador.transform.position;
            bool dentroEdificio = pos.x > -12.5f && pos.z > -9.2f;
            if (dentroEdificio)
            {
                float factor = Mathf.InverseLerp(umbralDano, densidadMaxima, RenderSettings.fogDensity);
                saludJugador.RespirarHumo(0.12f + 0.13f * factor);
            }
        }
    }
}
