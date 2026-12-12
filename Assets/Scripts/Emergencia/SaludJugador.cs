using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// La vida del jugador. Pierde vida por fuego y por humo (más rápido de pie que agachado).
public class SaludJugador : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] float vidaMaxima = 100f;
    [SerializeField] float danoPorSegundo = 12f;
    [SerializeField] float segundosEnLlamas = 1.2f;

    [Header("Humo")]
    [SerializeField] float danoHumoDePie = 3.5f;
    [SerializeField] float danoHumoAgachado = 0.7f;

    [Header("Referencias")]
    [SerializeField] ControladorPrimeraPersona controlador;
    [SerializeField] Slider barraVida;
    [SerializeField] Image pantallaRoja;
    [SerializeField] ParticleSystem llamasEnVista;
    [SerializeField] AudioSource sonidoQuemadura;
    [SerializeField] GameObject mensajeFinal;

    float vida;
    float tiempoEnLlamas;
    float tiempoEnHumo;
    bool derrotado;

    public bool EstaDerrotado => derrotado;
    public float PorcentajeVida => vidaMaxima > 0f ? vida / vidaMaxima : 0f;

    public void ConfigurarUI(ControladorPrimeraPersona ctrl, Slider barra, Image roja, ParticleSystem llamas, AudioSource sonido, GameObject msgFinal)
    {
        controlador = ctrl;
        barraVida = barra;
        pantallaRoja = roja;
        llamasEnVista = llamas;
        sonidoQuemadura = sonido;
        mensajeFinal = msgFinal;
    }

    void Start()
    {
        vida = vidaMaxima;
        if (barraVida != null)
        {
            barraVida.maxValue = vidaMaxima;
            barraVida.value = vida;
        }
        if (mensajeFinal != null)
        {
            mensajeFinal.SetActive(false);
        }
    }

    // La llama el fuego en cada cuadro mientras el jugador lo toca.
    public void Prender()
    {
        tiempoEnLlamas = segundosEnLlamas;
    }

    // La llama ZonaHumo o HumoAmbiente cuando el jugador respira humo denso.
    public void RespirarHumo(float multiplicador = 1f)
    {
        if (derrotado) return;
        tiempoEnHumo = 0.25f;
        bool agachado = controlador != null && controlador.EstaAgachado;
        float dano = (agachado ? danoHumoAgachado : danoHumoDePie) * multiplicador;
        AplicarDano(dano * Time.deltaTime);
    }

    void AplicarDano(float cantidad)
    {
        if (derrotado) return;
        vida -= cantidad;
        if (barraVida != null) barraVida.value = Mathf.Max(0f, vida);
        if (vida <= 0f)
        {
            Perder();
        }
    }

    void Update()
    {
        if (derrotado)
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            return;
        }

        if (tiempoEnHumo > 0f)
        {
            tiempoEnHumo -= Time.deltaTime;
        }

        bool ardiendo = tiempoEnLlamas > 0f;
        if (ardiendo)
        {
            tiempoEnLlamas -= Time.deltaTime;
            AplicarDano(danoPorSegundo * Time.deltaTime);
            if (derrotado) return;
        }

        MostrarQuemadura(ardiendo || tiempoEnHumo > 0f, ardiendo);
    }

    void MostrarQuemadura(bool mostrarRojo, bool ardiendo)
    {
        if (pantallaRoja != null)
        {
            float alfa = (1f - vida / vidaMaxima) * 0.45f;
            if (mostrarRojo)
            {
                alfa += 0.12f + Mathf.PingPong(Time.time * 2f, 0.12f);
            }
            Color color = pantallaRoja.color;
            color.a = Mathf.Clamp01(alfa);
            pantallaRoja.color = color;
        }

        if (llamasEnVista != null)
        {
            if (ardiendo && !llamasEnVista.isPlaying) llamasEnVista.Play();
            else if (!ardiendo && llamasEnVista.isPlaying) llamasEnVista.Stop();
        }

        if (sonidoQuemadura != null)
        {
            if (ardiendo && !sonidoQuemadura.isPlaying) sonidoQuemadura.Play();
            else if (!ardiendo && sonidoQuemadura.isPlaying) sonidoQuemadura.Stop();
        }
    }

    void Perder()
    {
        derrotado = true;
        vida = 0f;
        if (barraVida != null) barraVida.value = 0f;
        if (controlador != null) controlador.enabled = false;
        if (llamasEnVista != null) llamasEnVista.Stop();
        if (sonidoQuemadura != null) sonidoQuemadura.Stop();

        if (GestorSimulacro.Instancia != null)
        {
            GestorSimulacro.Instancia.FinalizarSimulacro(false, "Te venció el fuego o el humo antes de evacuar.");
        }
        else if (mensajeFinal != null)
        {
            mensajeFinal.SetActive(true);
        }

        Debug.Log("El jugador perdió.");
    }
}
