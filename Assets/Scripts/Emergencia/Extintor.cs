using UnityEngine;
using UnityEngine.InputSystem;

// Extintor portátil: se recoge con E y se dispara con clic izquierdo usando raycast + partículas.
public class Extintor : MonoBehaviour, IInteractuable
{
    [Header("Configuración")]
    [SerializeField] float alcance = 8f;
    [SerializeField] float radioChorro = 0.5f;
    [SerializeField] float potenciaApagadoPorSegundo = 110f;
    [SerializeField] ParticleSystem chorroEspuma;
    [SerializeField] AudioSource sonidoChorro;

    bool equipado;
    Transform camaraJugador;

    public bool EstaEquipado => equipado;

    public void ConfigurarParticulas(ParticleSystem espuma, AudioSource sonido)
    {
        chorroEspuma = espuma;
        sonidoChorro = sonido;
    }

    public string ObtenerTextoPrompt()
    {
        return "Recoger extintor";
    }

    public void Interactuar(InteractorJugador interactor)
    {
        if (equipado) return;

        equipado = true;
        camaraJugador = interactor.Camara;

        // Desactiva colisiones al equiparlo en la mano del jugador.
        foreach (Collider col in GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }

        if (interactor.ManoExtintor != null)
        {
            transform.SetParent(interactor.ManoExtintor);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
        }

        if (GestorSimulacro.Instancia != null)
        {
            GestorSimulacro.Instancia.MostrarAviso("Extintor equipado: mantén clic izquierdo para apagar fuegos pequeños.");
        }
    }

    void Update()
    {
        if (!equipado) return;

        bool disparando = Mouse.current != null && Mouse.current.leftButton.isPressed;

        if (chorroEspuma != null)
        {
            if (disparando && !chorroEspuma.isPlaying) chorroEspuma.Play();
            else if (!disparando && chorroEspuma.isPlaying) chorroEspuma.Stop();
        }

        if (sonidoChorro != null)
        {
            if (disparando && !sonidoChorro.isPlaying) sonidoChorro.Play();
            else if (!disparando && sonidoChorro.isPlaying) sonidoChorro.Stop();
        }

        if (disparando && camaraJugador != null)
        {
            Ray rayo = new Ray(camaraJugador.position, camaraJugador.forward);
            RaycastHit[] impactos = Physics.SphereCastAll(rayo, radioChorro, alcance, ~0, QueryTriggerInteraction.Collide);
            foreach (RaycastHit impacto in impactos)
            {
                Fuego fuego = impacto.collider.GetComponentInParent<Fuego>();
                if (fuego != null && fuego.EstaEncendido)
                {
                    bool apagable = fuego.RecibirExtintor(potenciaApagadoPorSegundo * Time.deltaTime);
                    if (!apagable && GestorSimulacro.Instancia != null)
                    {
                        GestorSimulacro.Instancia.MostrarAviso("¡Fuego demasiado grande! El extintor no puede apagarlo, ¡evacúa!");
                    }
                    break;
                }
            }
        }
    }
}

