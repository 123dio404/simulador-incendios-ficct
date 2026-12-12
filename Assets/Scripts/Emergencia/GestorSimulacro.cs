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
    int puntaje;
    bool misionAlarma;
    bool salvadoDocente;
    bool salvadoDecano;
    bool salvadoAuxiliar;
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

    public void RegistrarPersonaSalvada(string rol = "")
    {
        personasSalvadas++;
        puntaje += 150;
        if (rol.Contains("Docente")) salvadoDocente = true;
        else if (rol.Contains("Decano")) salvadoDecano = true;
        else if (rol.Contains("Auxiliar")) salvadoAuxiliar = true;

        MostrarAviso($"¡{rol} a salvo! +150 pts ({personasSalvadas}/{totalPersonasAtrapadas})");
        ActualizarHUD();
    }

    public void RegistrarPersonaGuiada()
    {
        personasGuiadas++;
        puntaje += 75;
        ActualizarHUD();
    }

    public void RegistrarFuegoApagado()
    {
        fuegosApagados++;
        puntaje += 50;
        MostrarAviso("¡Fuego pequeño apagado! +50 pts");
        ActualizarHUD();
    }

    public void CompletarMisionAlarma()
    {
        if (!misionAlarma) puntaje += 100;
        misionAlarma = true;
        MostrarAviso("Misión cumplida: Alarma activada (+100 pts).");
        ActualizarHUD();
    }

    public void CompletarMisionPuerta()
    {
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

        // Si el jugador trae personas rescatadas siguiéndolo cerca del patio, las cuenta a salvo al instante.
        if (controladorJugador != null)
        {
            PersonaAtrapada[] atrapadas = Object.FindObjectsByType<PersonaAtrapada>();
            foreach (PersonaAtrapada pa in atrapadas)
            {
                if (pa != null && pa.EstaRescatada && !pa.EstaASalvo)
                {
                    if (Vector3.Distance(pa.transform.position, controladorJugador.transform.position) <= 14f)
                    {
                        pa.MarcarASalvo();
                    }
                }
            }
        }

        bool exito = personasSalvadas >= totalPersonasAtrapadas && misionAlarma;
        if (exito)
        {
            puntaje += 200;
            FinalizarSimulacro(true, "¡Evacuaste la FICCT cumpliendo todas las misiones!");
        }
        else
        {
            MostrarAviso($"Aún faltan objetivos (Salvados: {personasSalvadas}/{totalPersonasAtrapadas}, Alarma: {(misionAlarma ? "Sí" : "No")}). ¡Puedes volver a buscarlos!");
        }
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
            textoDetalleResultado.text =
                $"{motivo}\n\n" +
                $"• Puntaje total: {puntaje} pts\n" +
                $"• Tiempo de evacuación: {tiempoSimulacro:F1} segundos\n" +
                $"• Atrapados salvados: {personasSalvadas} / {totalPersonasAtrapadas} " +
                $"(Docente: {(salvadoDocente ? "Sí" : "No")}, Decano: {(salvadoDecano ? "Sí" : "No")}, Auxiliar: {(salvadoAuxiliar ? "Sí" : "No")})\n" +
                $"• Desorientados guiados: {personasGuiadas}\n" +
                $"• Pulsador de alarma: {(misionAlarma ? "Cumplida" : "Pendiente")}\n" +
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
            $"<b>OBJETIVOS FICCT | Puntos: {puntaje}</b>\n" +
            $"[{(misionAlarma ? "X" : " ")}] Activar alarma [E]\n" +
            $"[{(salvadoDocente ? "X" : " ")}] Salvar Docente (PB)\n" +
            $"[{(salvadoDecano ? "X" : " ")}] Salvar Decano (P2)\n" +
            $"[{(salvadoAuxiliar ? "X" : " ")}] Salvar Auxiliar Lab (P4)\n" +
            $"[{(personasGuiadas > 0 ? "X" : " ")}] Guiar desorientados ({personasGuiadas})\n" +
            $"Fuegos apagados: {fuegosApagados}\n" +
            "<size=80%>WASD Mover | Shift Correr | Ctrl/C Agacharse | E Interactuar | Clic Extintor | P Inspección</size>";
    }

    public void ReiniciarEscena()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

