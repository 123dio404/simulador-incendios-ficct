using UnityEngine;

// Zona de humo denso: el jugador pierde vida más rápido de pie que agachado.
public class ZonaHumo : MonoBehaviour
{
    [SerializeField] float multiplicadorDano = 1f;
    [SerializeField] ParticleSystem particulasHumo;

    bool activa;
    SaludJugador jugadorDentro;

    public void Activar()
    {
        activa = true;
        if (particulasHumo != null) particulasHumo.Play();
    }

    public void Desactivar()
    {
        activa = false;
        jugadorDentro = null;
        if (particulasHumo != null) particulasHumo.Stop();
    }

    void Update()
    {
        if (!activa || jugadorDentro == null) return;
        jugadorDentro.RespirarHumo(multiplicadorDano);
    }

    void OnTriggerEnter(Collider otro)
    {
        SaludJugador salud = otro.GetComponent<SaludJugador>();
        if (salud != null) jugadorDentro = salud;
    }

    void OnTriggerExit(Collider otro)
    {
        if (otro.GetComponent<SaludJugador>() != null) jugadorDentro = null;
    }
}

