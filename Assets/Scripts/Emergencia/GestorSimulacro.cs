using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Coordina las misiones, avisos en pantalla, bloqueo de ruta y la pantalla final de resultados.
public class GestorSimulacro : MonoBehaviour
{
    public static GestorSimulacro Instancia { get; private set; }

    [Header("Parámetros")]
    [SerializeField] int totalPersonasAtrapadas = 3;
    [SerializeField] float segundosHastaBloqueoRuta = 20f;
    [SerializeField] RutaBloqueada rutaBloqueada;
    [SerializeField] ControladorPrimeraPersona controladorJugador;

    [Header("HUD en partida")]
    [SerializeField] TMP_Text textoMisiones;
    [SerializeField] TMP_Text textoAviso;
    [SerializeField] TMP_Text textoTiempo;

    [Header("Pantalla de resultados")]
    [SerializeField] GameObject panelResultados;
    [SerializeField] TMP_Text textoTituloResultado;
    [SerializeField] TMP_Text textoDetalleResultado;
    [SerializeField] Button botonReiniciar;

    float tiempoSimulacro;
    bool emergenciaActiva;
    bool simulacroTerminado;

    int personasSalvadas;
    int personasGuiadas;
    int fuegosApagados;
    bool misionAlarma;
    bool misionPuerta;
    Coroutine corrutinaAviso;

    public void Configurar(
        int totalAtrapadas,
        float segBloqueo,
        RutaBloqueada ruta,
        ControladorPrimeraPersona ctrl,
        TMP_Text misiones,
        TMP_Text aviso,
        TMP_Text tiempo,
        GameObject panelRes,
        TMP_Text tituloRes,
        TMP_Text detalleRes,
        Button btnReiniciar)
    {
        totalPersonasAtrapadas = totalAtrapadas;
        segundosHastaBloqueoRuta = segBloqueo;
        rutaBloqueada = ruta;
        controladorJugador = ctrl;
        textoMisiones = misiones;
        textoAviso = aviso;
        textoTiempo = tiempo;
        panelResultados = panelRes;
        textoTituloResultado = tituloRes;
        textoDetalleResultado = detalleRes;
        botonReiniciar = btnReiniciar;
    }

    void Awake()
    {
        Instancia = this;
    }

    void Start()
    {
        if (panelResultados != null) panelResultados.SetActive(false);
        if (textoAviso != null) textoAviso.gameObject.SetActive(false);
        if (botonReiniciar != null)
        {
            botonReiniciar.onClick.RemoveAllListeners();
            botonReiniciar.onClick.AddListener(ReiniciarEscena);
        }
        ActualizarHUD();
    }

    void Update()
    {
        if (simulacroTerminado)
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                ReiniciarEscena();
            }
            return;
        }

        if (emergenciaActiva)
        {
            tiempoSimulacro += Time.deltaTime;
        }

        if (textoTiempo != null)
        {
            if (emergenciaActiva)
            {
                textoTiempo.text = $"EMERGENCIA - Tiempo: {tiempoSimulacro:F1}s";
            }
            else
            {
                GestorEmergencia ge = GetComponent<GestorEmergencia>();
                if (ge != null && ge.EnModoInspeccion)
                {
                    textoTiempo.text = "MODO INSPECCIÓN (Sin fuego) - [P] para reanudar";
                }
                else
                {
                    float rest = ge != null ? Mathf.Max(0f, ge.TiempoRestante) : 0f;
                    textoTiempo.text = $"Normal (Incendio en {rest:F0}s) - [P] Modo Inspección";
                }
            }
        }
    }

    public void AlIniciarEmergencia()
    {
        if (emergenciaActiva) return;
        emergenciaActiva = true;
        MostrarAviso("¡ALARMA DE INCENDIO! Ayuda a las personas y evacúa al patio.");
        ActualizarHUD();
        StartCoroutine(RutinaBloqueoRuta());
    }

    IEnumerator RutinaBloqueoRuta()
    {
        yield return new WaitForSeconds(segundosHastaBloqueoRuta);
        if (!simulacroTerminado && rutaBloqueada != null)
        {
            rutaBloqueada.ActivarBloqueo();
        }
    }

    public void RegistrarPersonaSalvada()
    {
        personasSalvadas++;
        MostrarAviso($"¡Persona atrapada a salvo! ({personasSalvadas}/{totalPersonasAtrapadas})");
        ActualizarHUD();
    }

    public void RegistrarPersonaGuiada()
    {
        personasGuiadas++;
        ActualizarHUD();
    }

    public void RegistrarFuegoApagado()
    {
        fuegosApagados++;
        MostrarAviso("¡Fuego pequeño apagado!");
        ActualizarHUD();
    }

    public void CompletarMisionAlarma()
    {
        misionAlarma = true;
        MostrarAviso("Misión cumplida: Pulsador de alarma activado.");
        ActualizarHUD();
    }

    public void CompletarMisionPuerta()
    {
        misionPuerta = true;
        MostrarAviso("Misión cumplida: Puerta cortafuego cerrada, humo frenado.");
        ActualizarHUD();
    }

    public void JugadorLlegoAlPuntoEncuentro()
    {
        if (simulacroTerminado) return;
        if (!emergenciaActiva)
        {
            MostrarAviso("Aún no inicia la emergencia. Activa el pulsador de alarma o espera unos segundos.");
            return;
        }

        bool exito = personasSalvadas >= totalPersonasAtrapadas && (misionAlarma || misionPuerta);
        string motivo = exito
            ? "¡Evacuaste la FICCT cumpliendo las misiones!"
            : $"Llegaste al patio, pero faltaron objetivos (Salvados: {personasSalvadas}/{totalPersonasAtrapadas}).";

        FinalizarSimulacro(exito, motivo);
    }

    public void FinalizarSimulacro(bool exito, string motivo)
    {
        if (simulacroTerminado) return;
        simulacroTerminado = true;

        if (controladorJugador != null)
        {
            controladorJugador.enabled = false;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (panelResultados != null) panelResultados.SetActive(true);

        if (textoTituloResultado != null)
        {
            textoTituloResultado.text = exito ? "SIMULACRO: ÉXITO" : "SIMULACRO: FRACASO";
            textoTituloResultado.color = exito ? new Color(0.2f, 0.9f, 0.35f) : new Color(0.95f, 0.25f, 0.25f);
        }

        if (textoDetalleResultado != null)
        {
            int misionesExtra = (misionAlarma ? 1 : 0) + (misionPuerta ? 1 : 0);
            textoDetalleResultado.text =
                $"{motivo}\n\n" +
                $"• Tiempo de evacuación: {tiempoSimulacro:F1} segundos\n" +
                $"• Personas atrapadas salvadas: {personasSalvadas} / {totalPersonasAtrapadas}\n" +
                $"• Personas desorientadas guiadas: {personasGuiadas}\n" +
                $"• Misiones extra cumplidas: {misionesExtra} / 2\n" +
                $"   - Pulsador de alarma: {(misionAlarma ? "Sí" : "No")}\n" +
                $"   - Puerta cortafuego: {(misionPuerta ? "Sí" : "No")}\n" +
                $"• Fuegos pequeños apagados: {fuegosApagados}\n\n" +
                $"Presiona [R] o el botón para reiniciar.";
        }
    }

    public void MostrarAviso(string mensaje)
    {
        if (textoAviso == null) return;
        if (corrutinaAviso != null) StopCoroutine(corrutinaAviso);
        corrutinaAviso = StartCoroutine(RutinaAviso(mensaje));
    }

    IEnumerator RutinaAviso(string mensaje)
    {
        textoAviso.text = mensaje;
        textoAviso.gameObject.SetActive(true);
        yield return new WaitForSeconds(4.5f);
        textoAviso.gameObject.SetActive(false);
    }

    void ActualizarHUD()
    {
        if (textoMisiones == null) return;
        textoMisiones.text =
            "<b>MISIONES FICCT</b>\n" +
            $"[{(personasSalvadas >= totalPersonasAtrapadas ? "X" : " ")}] Salvar atrapados: {personasSalvadas}/{totalPersonasAtrapadas}\n" +
            $"[{(misionAlarma ? "X" : " ")}] Activar pulsador de alarma\n" +
            $"[{(misionPuerta ? "X" : " ")}] Cerrar puerta cortafuego\n" +
            $"[{(personasGuiadas > 0 ? "X" : " ")}] Guiar desorientados ({personasGuiadas})\n" +
            $"Fuegos apagados: {fuegosApagados}\n" +
            "<size=80%>WASD Mover | Shift Correr | Ctrl/C Agacharse | E Interactuar | Clic Extintor | P Modo Inspección</size>";
    }

    public void ReiniciarEscena()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

