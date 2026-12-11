using System.Collections.Generic;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Script de Editor que construye automáticamente el escenario completo de la FICCT (4 pisos,
// aulas, laboratorio, escaleras/rampas, patio, 2 salidas, >=20 personas, misiones, luces,
// señales, extintor, propagación de fuego/humo, ruta bloqueada, HUD y NavMesh Bake).
public static class ConstruirEscenarioFICCT
{
    const float AlturaPiso = 3.5f;
    const float XMin = -12f;
    const float XMax = 12f;
    const float XEsc = 7f;
    const float ZMin = -9f;
    const float ZMax = 9f;

    [MenuItem("FICCT/Construir Escenario FICCT Completo")]
    public static void Construir()
    {
        Scene escena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        escena.name = "FICCT";

        // Configurar luz solar inicial
        Light sol = Object.FindFirstObjectByType<Light>();
        if (sol != null)
        {
            sol.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            sol.intensity = 1.1f;
        }

        // Materiales
        Material matPiso = CargarOCrearMaterial("Assets/Materiales/Mat_Piso.mat", new Color(0.75f, 0.75f, 0.72f));
        Material matPared = CargarOCrearMaterial("Assets/Materiales/Mat_Pared.mat", new Color(0.88f, 0.86f, 0.82f));
        Material matPatio = CargarOCrearMaterial("Assets/Materiales/Mat_Patio.mat", new Color(0.32f, 0.45f, 0.30f));
        Material matLab = CargarOCrearMaterial("Assets/Materiales/Mat_Lab.mat", new Color(0.62f, 0.72f, 0.80f));
        Material matRampa = CargarOCrearMaterial("Assets/Materiales/Mat_Rampa.mat", new Color(0.55f, 0.55f, 0.58f));
        Material matSalida = CargarOCrearMaterial("Assets/Materiales/Mat_Salida.mat", new Color(0.15f, 0.8f, 0.3f));
        Material matAtrapada = CargarOCrearMaterial("Assets/Materiales/Mat_PersonaAtrapada.mat", new Color(0.95f, 0.45f, 0.1f));
        Material matDesorientada = CargarOCrearMaterial("Assets/Materiales/Mat_PersonaDesorientada.mat", new Color(0.9f, 0.8f, 0.15f));
        Material matSenal = CargarOCrearMaterial("Assets/Materiales/Mat_SenalEmergencia.mat", new Color(0.1f, 0.85f, 0.25f), true);

        GameObject rootEdificio = new GameObject("Edificio_FICCT");
        GameObject rootNavegable = new GameObject("Superficie_NavMesh");
        rootNavegable.transform.SetParent(rootEdificio.transform);

        // 1. Patio y camino exterior (Oeste + Sur)
        CrearCaja(rootNavegable.transform, "Patio_Sur", new Vector3(0f, -0.25f, -21f), new Vector3(44f, 0.5f, 24f), matPatio);
        CrearCaja(rootNavegable.transform, "Camino_Oeste", new Vector3(-16f, -0.25f, 0f), new Vector3(8f, 0.5f, 18f), matPatio);

        // Muros de contención exteriores del patio para que no se caiga del escenario
        CrearCaja(rootEdificio.transform, "Cerco_Sur", new Vector3(0f, 1f, -33f), new Vector3(44f, 2f, 0.4f), matPared);
        CrearCaja(rootEdificio.transform, "Cerco_Oeste", new Vector3(-20f, 1f, -12f), new Vector3(0.4f, 2f, 42f), matPared);
        CrearCaja(rootEdificio.transform, "Cerco_Este", new Vector3(22f, 1f, -21f), new Vector3(0.4f, 2f, 24f), matPared);

        // Punto de encuentro en el patio
        GameObject puntoEncuentroGO = new GameObject("PuntoEncuentro_Patio");
        puntoEncuentroGO.transform.position = new Vector3(0f, 0f, -22f);
        BoxCollider colZona = puntoEncuentroGO.AddComponent<BoxCollider>();
        colZona.isTrigger = true;
        colZona.size = new Vector3(8f, 4f, 8f);
        colZona.center = new Vector3(0f, 2f, 0f);
        puntoEncuentroGO.AddComponent<ZonaSegura>();

        GameObject discoPatio = CrearCaja(puntoEncuentroGO.transform, "Marcador_PuntoEncuentro", new Vector3(0f, 0.05f, 0f), new Vector3(6f, 0.1f, 6f), matSalida, false);
        discoPatio.transform.localPosition = new Vector3(0f, 0.05f, 0f);

        // Punto intermedio para variar rutas (Salida de Emergencia Oeste)
        GameObject waypointSalidaEmergencia = new GameObject("Waypoint_SalidaEmergencia");
        waypointSalidaEmergencia.transform.position = new Vector3(-15f, 0f, 0f);

        List<Light> lucesNormales = new List<Light>();
        List<Light> lucesEmergencia = new List<Light>();
        List<Transform[]> waypointsPorPiso = new List<Transform[]>();

        // 2. Construir los 4 pisos de la FICCT
        for (int p = 0; p < 4; p++)
        {
            float y = p * AlturaPiso;
            GameObject pisoGO = new GameObject($"Piso_{p + 1}");
            pisoGO.transform.SetParent(rootNavegable.transform);

            // Losa principal (X: -12 a +7, Z: -9 a +9)
            Material matEstePiso = (p == 1) ? matPiso : matPiso;
            CrearCaja(pisoGO.transform, $"Losa_Principal_P{p + 1}", new Vector3(-2.5f, y - 0.15f, 0f), new Vector3(19f, 0.3f, 18f), matEstePiso);

            // Losa del laboratorio (Piso 2, Noroeste) para diferenciarlo visualmente
            if (p == 1)
            {
                CrearCaja(pisoGO.transform, "Piso_Laboratorio", new Vector3(-7.25f, y + 0.01f, 5.5f), new Vector3(9.3f, 0.04f, 6.8f), matLab, false);
                CrearCaja(pisoGO.transform, "Mesa_Lab_1", new Vector3(-8.5f, y + 0.45f, 6.5f), new Vector3(2.8f, 0.9f, 1.0f), matPared);
                CrearCaja(pisoGO.transform, "Mesa_Lab_2", new Vector3(-5.0f, y + 0.45f, 6.5f), new Vector3(2.8f, 0.9f, 1.0f), matPared);
            }

            // Descansos de escalera en zona Este (X: +7 a +12)
            CrearCaja(pisoGO.transform, $"Descanso_Sur_P{p + 1}", new Vector3(9.5f, y - 0.15f, -7.5f), new Vector3(5f, 0.3f, 3f), matPiso);
            CrearCaja(pisoGO.transform, $"Descanso_Norte_P{p + 1}", new Vector3(9.5f, y - 0.15f, 7.5f), new Vector3(5f, 0.3f, 3f), matPiso);
            if (p == 0)
            {
                // En planta baja el área de escalera también tiene piso completo debajo
                CrearCaja(pisoGO.transform, "Losa_Escalera_P1", new Vector3(9.5f, y - 0.15f, 0f), new Vector3(5f, 0.3f, 12f), matPiso);
            }

            // Paredes exteriores del piso
            // Pared Norte (Z = +9)
            CrearCaja(pisoGO.transform, $"Pared_Norte_P{p + 1}", new Vector3(0f, y + AlturaPiso * 0.5f, ZMax), new Vector3(24f, AlturaPiso, 0.3f), matPared);
            // Pared Este (X = +12)
            CrearCaja(pisoGO.transform, $"Pared_Este_P{p + 1}", new Vector3(XMax, y + AlturaPiso * 0.5f, 0f), new Vector3(0.3f, AlturaPiso, 18f), matPared);

            // Pared Sur (Z = -9): en Piso 1 tiene abertura para Salida Principal (X: -1.5 a +1.5)
            if (p == 0)
            {
                CrearCaja(pisoGO.transform, "Pared_Sur_Izq_P1", new Vector3(-6.75f, y + AlturaPiso * 0.5f, ZMin), new Vector3(10.5f, AlturaPiso, 0.3f), matPared);
                CrearCaja(pisoGO.transform, "Pared_Sur_Der_P1", new Vector3(6.75f, y + AlturaPiso * 0.5f, ZMin), new Vector3(10.5f, AlturaPiso, 0.3f), matPared);
            }
            else
            {
                CrearCaja(pisoGO.transform, $"Pared_Sur_P{p + 1}", new Vector3(0f, y + AlturaPiso * 0.5f, ZMin), new Vector3(24f, AlturaPiso, 0.3f), matPared);
            }

            // Pared Oeste (X = -12): en Piso 1 tiene abertura para Salida de Emergencia (Z: -1.5 a +1.5)
            if (p == 0)
            {
                CrearCaja(pisoGO.transform, "Pared_Oeste_Sur_P1", new Vector3(XMin, y + AlturaPiso * 0.5f, -5.25f), new Vector3(0.3f, AlturaPiso, 7.5f), matPared);
                CrearCaja(pisoGO.transform, "Pared_Oeste_Norte_P1", new Vector3(XMin, y + AlturaPiso * 0.5f, 5.25f), new Vector3(0.3f, AlturaPiso, 7.5f), matPared);
            }
            else
            {
                CrearCaja(pisoGO.transform, $"Pared_Oeste_P{p + 1}", new Vector3(XMin, y + AlturaPiso * 0.5f, 0f), new Vector3(0.3f, AlturaPiso, 18f), matPared);
            }

            // Paredes internas de aulas (pasillo central Z: -2 a +2)
            // Separación entre aula Oeste y aula Este
            CrearCaja(pisoGO.transform, $"Div_Norte_P{p + 1}", new Vector3(-2.5f, y + AlturaPiso * 0.5f, 5.5f), new Vector3(0.25f, AlturaPiso, 7f), matPared);
            CrearCaja(pisoGO.transform, $"Div_Sur_P{p + 1}", new Vector3(-2.5f, y + AlturaPiso * 0.5f, -5.5f), new Vector3(0.25f, AlturaPiso, 7f), matPared);

            // Paredes del pasillo con puertas (Z = +2 y Z = -2)
            // Puerta Aula Norte-Oeste en X = -7.25 (hueco de 2.4m: -8.45 a -6.05)
            CrearCaja(pisoGO.transform, $"Pasillo_NO_A_P{p + 1}", new Vector3(-10.225f, y + AlturaPiso * 0.5f, 2f), new Vector3(3.55f, AlturaPiso, 0.25f), matPared);
            CrearCaja(pisoGO.transform, $"Pasillo_NO_B_P{p + 1}", new Vector3(-4.275f, y + AlturaPiso * 0.5f, 2f), new Vector3(3.55f, AlturaPiso, 0.25f), matPared);

            // Puerta Aula Norte-Este en X = +2.25 (hueco de 2.4m: +1.05 a +3.45)
            CrearCaja(pisoGO.transform, $"Pasillo_NE_A_P{p + 1}", new Vector3(-0.725f, y + AlturaPiso * 0.5f, 2f), new Vector3(3.55f, AlturaPiso, 0.25f), matPared);
            CrearCaja(pisoGO.transform, $"Pasillo_NE_B_P{p + 1}", new Vector3(5.225f, y + AlturaPiso * 0.5f, 2f), new Vector3(3.55f, AlturaPiso, 0.25f), matPared);

            // Puerta Aula Sur-Oeste en X = -7.25
            CrearCaja(pisoGO.transform, $"Pasillo_SO_A_P{p + 1}", new Vector3(-10.225f, y + AlturaPiso * 0.5f, -2f), new Vector3(3.55f, AlturaPiso, 0.25f), matPared);
            CrearCaja(pisoGO.transform, $"Pasillo_SO_B_P{p + 1}", new Vector3(-4.275f, y + AlturaPiso * 0.5f, -2f), new Vector3(3.55f, AlturaPiso, 0.25f), matPared);

            // Puerta Aula Sur-Este en X = +2.25
            CrearCaja(pisoGO.transform, $"Pasillo_SE_A_P{p + 1}", new Vector3(-0.725f, y + AlturaPiso * 0.5f, -2f), new Vector3(3.55f, AlturaPiso, 0.25f), matPared);
            CrearCaja(pisoGO.transform, $"Pasillo_SE_B_P{p + 1}", new Vector3(5.225f, y + AlturaPiso * 0.5f, -2f), new Vector3(3.55f, AlturaPiso, 0.25f), matPared);

            // Rampas / Escaleras entre piso p y piso p+1
            if (p < 3)
            {
                bool subeHaciaNorte = (p % 2 == 0);
                float xRampa = subeHaciaNorte ? 8.3f : 10.7f;
                float zInicio = subeHaciaNorte ? -6f : 6f;
                float zFin = subeHaciaNorte ? 6f : -6f;
                Vector3 inicio = new Vector3(xRampa, y, zInicio);
                Vector3 fin = new Vector3(xRampa, y + AlturaPiso, zFin);
                Vector3 centroRampa = (inicio + fin) * 0.5f;
                float largoRampa = Vector3.Distance(inicio, fin);

                GameObject rampa = GameObject.CreatePrimitive(PrimitiveType.Cube);
                rampa.name = $"Escalera_Rampa_P{p + 1}_a_P{p + 2}";
                rampa.transform.SetParent(pisoGO.transform);
                rampa.transform.position = centroRampa - new Vector3(0f, 0.12f, 0f);
                rampa.transform.LookAt(fin - new Vector3(0f, 0.12f, 0f));
                rampa.transform.localScale = new Vector3(2.2f, 0.25f, largoRampa + 0.4f);
                rampa.GetComponent<Renderer>().sharedMaterial = matRampa;
            }

            // Luces normales (blancas) y luces de emergencia (rojas) en cada piso
            Light luzNormal = CrearLuz($"LuzNormal_P{p + 1}", rootEdificio.transform, new Vector3(-2f, y + 3.1f, 0f), new Color(1f, 0.97f, 0.9f), 2.2f, 18f, true);
            lucesNormales.Add(luzNormal);
            Light luzNormalEsc = CrearLuz($"LuzNormal_Esc_P{p + 1}", rootEdificio.transform, new Vector3(9.5f, y + 3.1f, 0f), new Color(1f, 0.97f, 0.9f), 1.8f, 14f, true);
            lucesNormales.Add(luzNormalEsc);

            Light luzEmerg = CrearLuz($"LuzEmergencia_P{p + 1}", rootEdificio.transform, new Vector3(-2f, y + 3.0f, 0f), new Color(1f, 0.15f, 0.1f), 0f, 16f, false);
            lucesEmergencia.Add(luzEmerg);

            // Waypoints de actividad previa para este piso
            Transform wpRoot = new GameObject($"Waypoints_P{p + 1}").transform;
            wpRoot.SetParent(rootEdificio.transform);
            Transform[] wps = new Transform[]
            {
                CrearPunto(wpRoot, $"WP_PasilloOeste_P{p + 1}", new Vector3(-8f, y, 0f)),
                CrearPunto(wpRoot, $"WP_PasilloEste_P{p + 1}", new Vector3(4f, y, 0f)),
                CrearPunto(wpRoot, $"WP_AulaNO_P{p + 1}", new Vector3(-7.25f, y, 5.5f)),
                CrearPunto(wpRoot, $"WP_AulaNE_P{p + 1}", new Vector3(2.25f, y, 5.5f)),
                CrearPunto(wpRoot, $"WP_AulaSO_P{p + 1}", new Vector3(-7.25f, y, -5.5f)),
                CrearPunto(wpRoot, $"WP_AulaSE_P{p + 1}", new Vector3(2.25f, y, -5.5f)),
            };
            waypointsPorPiso.Add(wps);
        }

        // Techo del 4to piso
        CrearCaja(rootEdificio.transform, "Techo_FICCT", new Vector3(0f, 4 * AlturaPiso, 0f), new Vector3(24.4f, 0.3f, 18.4f), matPared);

        // 3. Bake automático del NavMesh
        NavMeshSurface superficie = rootNavegable.AddComponent<NavMeshSurface>();
        superficie.collectObjects = CollectObjects.Children;
        superficie.BuildNavMesh();

        // 4. Jugador y cámara
        GameObject jugador = CrearJugador(new Vector3(0f, 0.1f, -4f), out ControladorPrimeraPersona ctrlJugador, out SaludJugador saludJugador, out InteractorJugador interactorJugador);
        LimiteEscenario limite = jugador.AddComponent<LimiteEscenario>();
        limite.Configurar(ctrlJugador, new Bounds(new Vector3(0f, 6f, -8f), new Vector3(48f, 24f, 56f)));

        // 5. Señales de salida (Shader Graph / URP)
        SenalSalida senalPrincipal = CrearSenalSalida(rootEdificio.transform, "Senal_SalidaPrincipal", new Vector3(0f, 2.7f, -8.8f), Vector3.zero, matSenal);
        SenalSalida senalEmergencia = CrearSenalSalida(rootEdificio.transform, "Senal_SalidaEmergencia", new Vector3(-11.8f, 2.7f, 0f), new Vector3(0f, 90f, 0f), matSenal);
        SenalSalida senalEscP2 = CrearSenalSalida(rootEdificio.transform, "Senal_Escalera_P2", new Vector3(6.8f, AlturaPiso + 2.7f, 0f), new Vector3(0f, -90f, 0f), matSenal);

        // 6. Fuego, propagación y humo
        GameObject prefabFuego = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Fuego.prefab");
        List<Fuego> focosIniciales = new List<Fuego>();
        List<Fuego> focosPropagacion = new List<Fuego>();
        List<ZonaHumo> zonasHumo = new List<ZonaHumo>();

        // Fuegos pequeños (apagables con extintor)
        focosIniciales.Add(CrearFuego(prefabFuego, rootEdificio.transform, "Fuego_Pequeno_P1", new Vector3(-6f, 0f, 0.8f), true));
        focosIniciales.Add(CrearFuego(prefabFuego, rootEdificio.transform, "Fuego_Pequeno_Lab_P2", new Vector3(-6f, AlturaPiso, 4.5f), true));
        // Fuego grande inicial (no apagable)
        focosIniciales.Add(CrearFuego(prefabFuego, rootEdificio.transform, "Fuego_Grande_Aula302", new Vector3(3f, 2 * AlturaPiso, -5f), false));

        // Fuegos de propagación progresiva
        focosPropagacion.Add(CrearFuego(prefabFuego, rootEdificio.transform, "Fuego_Prop_P2_Pasillo", new Vector3(1f, AlturaPiso, 0f), true));
        focosPropagacion.Add(CrearFuego(prefabFuego, rootEdificio.transform, "Fuego_Prop_P3_Pasillo", new Vector3(-4f, 2 * AlturaPiso, 0f), false));
        focosPropagacion.Add(CrearFuego(prefabFuego, rootEdificio.transform, "Fuego_Prop_P4_Pasillo", new Vector3(2f, 3 * AlturaPiso, 0f), false));

        // Zonas de humo denso (más daño de pie que agachado)
        zonasHumo.Add(CrearZonaHumo(rootEdificio.transform, "ZonaHumo_Lab_P2", new Vector3(-6f, AlturaPiso + 1.2f, 3f), new Vector3(8f, 2.5f, 8f)));
        zonasHumo.Add(CrearZonaHumo(rootEdificio.transform, "ZonaHumo_Pasillo_P3", new Vector3(0f, 2 * AlturaPiso + 1.2f, 0f), new Vector3(12f, 2.5f, 4f)));

        // 7. Ruta bloqueada (Salida Principal bloqueada tras 20s)
        RutaBloqueada rutaBloqueada = CrearRutaBloqueada(rootEdificio.transform, new Vector3(0f, 0f, -9.2f), prefabFuego, senalPrincipal);

        // 8. Extintores (Piso 1 y Piso 2)
        CrearExtintor(rootEdificio.transform, "Extintor_P1", new Vector3(3.5f, 0.9f, 1.5f));
        CrearExtintor(rootEdificio.transform, "Extintor_P2", new Vector3(3.5f, AlturaPiso + 0.9f, 1.5f));

        // 9. Gestores de Emergencia y Simulacro
        GameObject gestoresGO = new GameObject("Gestores_Emergencia");
        GestorEmergencia gestorEmergencia = gestoresGO.AddComponent<GestorEmergencia>();
        gestorEmergencia.Configurar(18f);

        LucesAlarma lucesAlarma = gestoresGO.AddComponent<LucesAlarma>();
        lucesAlarma.Configurar(lucesEmergencia.ToArray(), lucesNormales.ToArray(), sol);

        HumoAmbiente humoAmbiente = gestoresGO.AddComponent<HumoAmbiente>();
        humoAmbiente.ConfigurarSalud(saludJugador);

        PropagadorIncendio propagador = gestoresGO.AddComponent<PropagadorIncendio>();
        propagador.Configurar(focosIniciales, focosPropagacion, zonasHumo);

        AudioSource audioAlarma = gestoresGO.AddComponent<AudioSource>();
        audioAlarma.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Alarma.wav");
        audioAlarma.loop = true;
        audioAlarma.playOnAwake = false;
        audioAlarma.volume = 0.55f;

        // 10. Misiones extra: Pulsador de Alarma y Puerta Cortafuego
        CrearPulsadorAlarma(rootEdificio.transform, new Vector3(-2.5f, 1.3f, -1.8f), gestorEmergencia);
        CrearPuertaCortafuego(rootEdificio.transform, new Vector3(-2.5f, AlturaPiso, 0f), propagador, new ZonaHumo[] { zonasHumo[0] });

        // 11. 24 Personas normales + 3 Personas atrapadas
        GameObject prefabPersona = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Persona.prefab");
        List<PersonaEvacuando> personasNormales = new List<PersonaEvacuando>();
        Transform rootPersonas = new GameObject("Personas_FICCT").transform;

        int contador = 0;
        for (int p = 0; p < 4; p++)
        {
            Transform[] wps = waypointsPorPiso[p];
            for (int i = 0; i < 6; i++)
            {
                contador++;
                Vector3 posSpawn = wps[i % wps.Length].position + new Vector3((i % 2 == 0 ? 0.5f : -0.5f), 0f, 0.4f);
                bool esDesorientada = (contador == 9 || contador == 16);
                Transform intermedio = (contador % 3 == 0) ? waypointSalidaEmergencia.transform : null;
                float velNormal = 1.4f + (contador % 4) * 0.2f;
                float velEvac = 3.0f + (contador % 5) * 0.35f;

                PersonaEvacuando pe = CrearPersonaNormal(
                    prefabPersona, rootPersonas, $"Persona_{contador:00}_P{p + 1}",
                    posSpawn, puntoEncuentroGO.transform, intermedio, wps,
                    esDesorientada, velNormal, velEvac,
                    esDesorientada ? matDesorientada : null);
                personasNormales.Add(pe);
            }
        }

        // 3 Personas atrapadas en Piso 2 (Lab), Piso 3 y Piso 4
        CrearPersonaAtrapada(prefabPersona, rootPersonas, "Atrapada_1_Lab_P2", new Vector3(-8f, AlturaPiso, 5f), puntoEncuentroGO.transform, matAtrapada);
        CrearPersonaAtrapada(prefabPersona, rootPersonas, "Atrapada_2_Aula301_P3", new Vector3(-7.25f, 2 * AlturaPiso, 6f), puntoEncuentroGO.transform, matAtrapada);
        CrearPersonaAtrapada(prefabPersona, rootPersonas, "Atrapada_3_Aula401_P4", new Vector3(2.25f, 3 * AlturaPiso, 6f), puntoEncuentroGO.transform, matAtrapada);

        // 12. Canvas HUD + Pantalla de Resultados
        GestorSimulacro gestorSimulacro = gestoresGO.AddComponent<GestorSimulacro>();
        CrearHUDyResultados(ctrlJugador, saludJugador, interactorJugador, gestorSimulacro, rutaBloqueada);

        // 13. Conectar eventos persistentes al iniciar la emergencia
        SerializedObject soEmergencia = new SerializedObject(gestorEmergencia);
        SerializedProperty propEvento = soEmergencia.FindProperty("alIniciarEmergencia");
        UnityEvent evento = new UnityEvent();
        UnityEventTools.AddPersistentListener(evento, gestorSimulacro.AlIniciarEmergencia);
        UnityEventTools.AddPersistentListener(evento, lucesAlarma.Activar);
        UnityEventTools.AddPersistentListener(evento, humoAmbiente.Activar);
        UnityEventTools.AddPersistentListener(evento, propagador.IniciarPropagacion);
        UnityEventTools.AddPersistentListener(evento, audioAlarma.Play);
        UnityEventTools.AddPersistentListener(evento, senalPrincipal.ActivarEmergencia);
        UnityEventTools.AddPersistentListener(evento, senalEmergencia.ActivarEmergencia);
        UnityEventTools.AddPersistentListener(evento, senalEscP2.ActivarEmergencia);

        foreach (PersonaEvacuando pe in personasNormales)
        {
            UnityEventTools.AddPersistentListener(evento, pe.Evacuar);
        }

        // Guardar la escena
        gestorEmergencia.Configurar(18f, evento);
        EditorUtility.SetDirty(gestorEmergencia);
        EditorSceneManager.SaveScene(escena, "Assets/Scenes/FICCT.unity");

        // Asegurar que FICCT.unity esté primera en Build Settings
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/FICCT.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Escenario.unity", true)
        };

        AssetDatabase.SaveAssets();
        Debug.Log("¡Escenario FICCT completo construido en Assets/Scenes/FICCT.unity!");
    }

    static Material CargarOCrearMaterial(string ruta, Color color, bool emisivo = false)
    {
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (mat != null) return mat;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        mat = new Material(shader);
        mat.SetColor("_BaseColor", color);
        mat.color = color;
        if (emisivo)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * 1.5f);
        }
        AssetDatabase.CreateAsset(mat, ruta);
        return mat;
    }

    static GameObject CrearCaja(Transform padre, string nombre, Vector3 pos, Vector3 escala, Material mat, bool conCollider = true)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = nombre;
        go.transform.SetParent(padre);
        go.transform.position = pos;
        go.transform.localScale = escala;
        if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
        if (!conCollider) Object.DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }

    static Light CrearLuz(string nombre, Transform padre, Vector3 pos, Color color, float intensidad, float rango, bool encendida)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre);
        go.transform.position = pos;
        Light l = go.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = color;
        l.intensity = intensidad;
        l.range = rango;
        l.enabled = encendida;
        return l;
    }

    static Transform CrearPunto(Transform padre, string nombre, Vector3 pos)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre);
        go.transform.position = pos;
        return go.transform;
    }

    static GameObject CrearJugador(Vector3 pos, out ControladorPrimeraPersona ctrl, out SaludJugador salud, out InteractorJugador interactor)
    {
        GameObject jugador = new GameObject("Jugador");
        jugador.transform.position = pos;

        CharacterController cc = jugador.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = 0.35f;
        cc.center = new Vector3(0f, 0.9f, 0f);

        GameObject camGO = new GameObject("CamaraJugador");
        camGO.transform.SetParent(jugador.transform);
        camGO.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        Camera cam = camGO.AddComponent<Camera>();
        camGO.tag = "MainCamera";
        camGO.AddComponent<AudioListener>();

        // Mano para equipar el extintor
        GameObject mano = new GameObject("ManoExtintor");
        mano.transform.SetParent(camGO.transform);
        mano.transform.localPosition = new Vector3(0.32f, -0.25f, 0.5f);

        ctrl = jugador.AddComponent<ControladorPrimeraPersona>();
        InputActionAsset actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions");
        InputActionReference refMove = actions != null ? InputActionReference.Create(actions.FindAction("Player/Move")) : null;
        InputActionReference refLook = actions != null ? InputActionReference.Create(actions.FindAction("Player/Look")) : null;
        InputActionReference refSprint = actions != null ? InputActionReference.Create(actions.FindAction("Player/Sprint")) : null;
        ctrl.ConfigurarReferencias(camGO.transform, refMove, refLook, refSprint);

        salud = jugador.AddComponent<SaludJugador>();
        interactor = jugador.AddComponent<InteractorJugador>();

        // Destruir Main Camera por defecto si existe otra
        Camera[] cams = Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);
        foreach (Camera c in cams)
        {
            if (c != cam) Object.DestroyImmediate(c.gameObject);
        }

        return jugador;
    }

    static Fuego CrearFuego(GameObject prefab, Transform padre, string nombre, Vector3 pos, bool esPequeno)
    {
        GameObject go = prefab != null ? (GameObject)PrefabUtility.InstantiatePrefab(prefab, padre) : new GameObject(nombre);
        go.name = nombre;
        go.transform.position = pos;
        go.transform.localScale = esPequeno ? Vector3.one * 0.85f : Vector3.one * 1.9f;
        Fuego f = go.GetComponent<Fuego>();
        if (f == null) f = go.AddComponent<Fuego>();
        f.Configurar(esPequeno, esPequeno ? 80f : 9999f);
        return f;
    }

    static ZonaHumo CrearZonaHumo(Transform padre, string nombre, Vector3 pos, Vector3 tamano)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre);
        go.transform.position = pos;
        BoxCollider col = go.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = tamano;

        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startColor = new Color(0.25f, 0.25f, 0.25f, 0.45f);
        main.startSize = 2.5f;
        main.startLifetime = 4f;
        main.playOnAwake = false;
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = tamano;

        ZonaHumo zh = go.AddComponent<ZonaHumo>();
        SerializedObject so = new SerializedObject(zh);
        so.FindProperty("particulasHumo").objectReferenceValue = ps;
        so.ApplyModifiedPropertiesWithoutUndo();
        return zh;
    }

    static RutaBloqueada CrearRutaBloqueada(Transform padre, Vector3 pos, GameObject prefabFuego, SenalSalida senal)
    {
        GameObject go = new GameObject("RutaBloqueada_SalidaPrincipal");
        go.transform.SetParent(padre);
        go.transform.position = pos;

        NavMeshObstacle obs = go.AddComponent<NavMeshObstacle>();
        obs.shape = NavMeshObstacleShape.Box;
        obs.size = new Vector3(3.4f, 3f, 1.8f);
        obs.carving = true;
        obs.enabled = false;

        GameObject visual = CrearCaja(go.transform, "Escombros", pos + new Vector3(0f, 1f, 0f), new Vector3(3.2f, 2f, 1.2f), null);
        visual.SetActive(false);

        Fuego fuego = CrearFuego(prefabFuego, go.transform, "Fuego_Bloqueo", pos, false);

        RutaBloqueada rb = go.AddComponent<RutaBloqueada>();
        rb.Configurar(visual, fuego, senal);
        return rb;
    }

    static void CrearExtintor(Transform padre, string nombre, Vector3 pos)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = nombre;
        go.transform.SetParent(padre);
        go.transform.position = pos;
        go.transform.localScale = new Vector3(0.22f, 0.35f, 0.22f);
        go.GetComponent<Renderer>().sharedMaterial = CargarOCrearMaterial("Assets/Materiales/Mat_Extintor.mat", new Color(0.85f, 0.1f, 0.1f));

        GameObject psGO = new GameObject("ChorroEspuma");
        psGO.transform.SetParent(go.transform);
        psGO.transform.localPosition = new Vector3(0f, 0.35f, 0.5f);
        ParticleSystem ps = psGO.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startColor = Color.white;
        main.startSpeed = 8f;
        main.startSize = 0.25f;
        main.startLifetime = 0.7f;
        main.playOnAwake = false;
        var emission = ps.emission;
        emission.rateOverTime = 45f;

        Extintor ext = go.AddComponent<Extintor>();
        ext.ConfigurarParticulas(ps, null);
    }

    static void CrearPulsadorAlarma(Transform padre, Vector3 pos, GestorEmergencia gestor)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "Pulsador_Alarma_Mision";
        go.transform.SetParent(padre);
        go.transform.position = pos;
        go.transform.localScale = new Vector3(0.35f, 0.35f, 0.15f);
        Renderer rend = go.GetComponent<Renderer>();
        rend.sharedMaterial = CargarOCrearMaterial("Assets/Materiales/Mat_Pulsador.mat", new Color(0.95f, 0.15f, 0.15f));

        PulsadorAlarma pulsador = go.AddComponent<PulsadorAlarma>();
        pulsador.Configurar(gestor, rend);
    }

    static void CrearPuertaCortafuego(Transform padre, Vector3 pos, PropagadorIncendio prop, ZonaHumo[] humos)
    {
        GameObject marco = new GameObject("Puerta_Cortafuego_Mision");
        marco.transform.SetParent(padre);
        marco.transform.position = pos;

        GameObject hoja = GameObject.CreatePrimitive(PrimitiveType.Cube);
        hoja.name = "Hoja_Puerta";
        hoja.transform.SetParent(marco.transform);
        hoja.transform.localPosition = new Vector3(0f, 1.3f, 0f);
        hoja.transform.localScale = new Vector3(0.18f, 2.6f, 3.6f);
        hoja.GetComponent<Renderer>().sharedMaterial = CargarOCrearMaterial("Assets/Materiales/Mat_PuertaCortafuego.mat", new Color(0.7f, 0.25f, 0.15f));

        PuertaCortafuego pc = marco.AddComponent<PuertaCortafuego>();
        pc.Configurar(hoja.transform, prop, humos);
    }

    static SenalSalida CrearSenalSalida(Transform padre, string nombre, Vector3 pos, Vector3 rot, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = nombre;
        go.transform.SetParent(padre);
        go.transform.position = pos;
        go.transform.eulerAngles = rot;
        go.transform.localScale = new Vector3(1.6f, 0.45f, 0.1f);
        go.GetComponent<Renderer>().sharedMaterial = mat;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        return go.AddComponent<SenalSalida>();
    }

    static PersonaEvacuando CrearPersonaNormal(
        GameObject prefab, Transform padre, string nombre, Vector3 pos,
        Transform encuentro, Transform intermedio, Transform[] wps,
        bool desorientada, float velNormal, float velEvac, Material matEspecial)
    {
        GameObject go = prefab != null ? (GameObject)PrefabUtility.InstantiatePrefab(prefab, padre) : GameObject.CreatePrimitive(PrimitiveType.Capsule);
        go.name = nombre;
        go.transform.position = pos;

        NavMeshAgent agente = go.GetComponent<NavMeshAgent>();
        if (agente == null) agente = go.AddComponent<NavMeshAgent>();
        agente.speed = velNormal;
        agente.radius = 0.35f;

        if (matEspecial != null)
        {
            foreach (Renderer r in go.GetComponentsInChildren<Renderer>()) r.sharedMaterial = matEspecial;
        }

        PersonaEvacuando pe = go.GetComponent<PersonaEvacuando>();
        if (pe == null) pe = go.AddComponent<PersonaEvacuando>();
        Transform cuerpo = go.transform.childCount > 0 ? go.transform.GetChild(0) : go.transform;
        pe.Configurar(encuentro, intermedio, wps, desorientada, velNormal, velEvac, cuerpo);
        return pe;
    }

    static void CrearPersonaAtrapada(GameObject prefab, Transform padre, string nombre, Vector3 pos, Transform encuentro, Material mat)
    {
        GameObject go = prefab != null ? (GameObject)PrefabUtility.InstantiatePrefab(prefab, padre) : GameObject.CreatePrimitive(PrimitiveType.Capsule);
        go.name = nombre;
        go.transform.position = pos;

        PersonaEvacuando antiguo = go.GetComponent<PersonaEvacuando>();
        if (antiguo != null) Object.DestroyImmediate(antiguo);

        foreach (Renderer r in go.GetComponentsInChildren<Renderer>()) r.sharedMaterial = mat;

        PersonaAtrapada pa = go.AddComponent<PersonaAtrapada>();
        Transform cuerpo = go.transform.childCount > 0 ? go.transform.GetChild(0) : go.transform;
        pa.Configurar(encuentro, cuerpo);
    }

    static void CrearHUDyResultados(
        ControladorPrimeraPersona ctrl, SaludJugador salud,
        InteractorJugador interactor, GestorSimulacro gestor, RutaBloqueada rutaBloqueada)
    {
        GameObject canvasGO = new GameObject("HUD_Simulacro");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        // EventSystem para botón Reiniciar
        if (Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject esGO = new GameObject("EventSystem");
            esGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
            esGO.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }

        // Pantalla roja de daño
        Image roja = CrearPanel(canvasGO.transform, "PantallaRoja", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.8f, 0f, 0f, 0f));
        roja.raycastTarget = false;

        // Barra de vida arriba izquierda
        GameObject barraGO = new GameObject("BarraVida");
        barraGO.transform.SetParent(canvasGO.transform, false);
        RectTransform rtBarra = barraGO.AddComponent<RectTransform>();
        rtBarra.anchorMin = new Vector2(0f, 1f);
        rtBarra.anchorMax = new Vector2(0f, 1f);
        rtBarra.pivot = new Vector2(0f, 1f);
        rtBarra.anchoredPosition = new Vector2(20f, -20f);
        rtBarra.sizeDelta = new Vector2(260f, 24f);
        Slider slider = barraGO.AddComponent<Slider>();
        Image bg = CrearPanel(barraGO.transform, "Fondo", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.15f, 0.15f, 0.15f, 0.85f));
        Image fill = CrearPanel(barraGO.transform, "Relleno", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.2f, 0.85f, 0.3f, 1f));
        slider.fillRect = fill.rectTransform;
        slider.targetGraphic = bg;

        // Textos HUD
        TMP_Text txtTiempo = CrearTexto(canvasGO.transform, "TextoTiempo", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -52f), new Vector2(460f, 30f), 18, TextAlignmentOptions.Left);
        TMP_Text txtMisiones = CrearTexto(canvasGO.transform, "TextoMisiones", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-20f, -20f), new Vector2(360f, 220f), 16, TextAlignmentOptions.TopRight);
        TMP_Text txtPrompt = CrearTexto(canvasGO.transform, "TextoPrompt", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -45f), new Vector2(480f, 40f), 20, TextAlignmentOptions.Center);
        TMP_Text txtAviso = CrearTexto(canvasGO.transform, "TextoAviso", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -95f), new Vector2(720f, 45f), 20, TextAlignmentOptions.Center);
        txtAviso.color = Color.yellow;

        // Panel de Resultados
        Image panelResImg = CrearPanel(canvasGO.transform, "PanelResultados", new Vector2(0.2f, 0.15f), new Vector2(0.8f, 0.85f), Vector2.zero, Vector2.zero, new Color(0.08f, 0.08f, 0.12f, 0.94f));
        TMP_Text txtTitulo = CrearTexto(panelResImg.transform, "TituloResultado", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -35f), new Vector2(560f, 50f), 30, TextAlignmentOptions.Center);
        TMP_Text txtDetalle = CrearTexto(panelResImg.transform, "DetalleResultado", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 10f), new Vector2(560f, 280f), 19, TextAlignmentOptions.Center);

        GameObject btnGO = new GameObject("BotonReiniciar");
        btnGO.transform.SetParent(panelResImg.transform, false);
        RectTransform rtBtn = btnGO.AddComponent<RectTransform>();
        rtBtn.anchorMin = new Vector2(0.5f, 0f);
        rtBtn.anchorMax = new Vector2(0.5f, 0f);
        rtBtn.pivot = new Vector2(0.5f, 0f);
        rtBtn.anchoredPosition = new Vector2(0f, 25f);
        rtBtn.sizeDelta = new Vector2(220f, 48f);
        Image btnImg = btnGO.AddComponent<Image>();
        btnImg.color = new Color(0.2f, 0.55f, 0.9f, 1f);
        Button btn = btnGO.AddComponent<Button>();
        TMP_Text txtBtn = CrearTexto(btnGO.transform, "TextoBoton", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(200f, 40f), 20, TextAlignmentOptions.Center);
        txtBtn.text = "Reiniciar simulacro";

        // Conectar referencias
        salud.ConfigurarUI(ctrl, slider, roja, null, null, panelResImg.gameObject);
        Transform camJugador = ctrl.transform.Find("CamaraJugador");
        Transform mano = camJugador != null ? camJugador.Find("ManoExtintor") : null;
        interactor.Configurar(camJugador, txtPrompt, mano);
        gestor.Configurar(3, 20f, rutaBloqueada, ctrl, txtMisiones, txtAviso, txtTiempo, panelResImg.gameObject, txtTitulo, txtDetalle, btn);
    }

    static Image CrearPanel(Transform padre, string nombre, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, Color color)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;
        Image img = go.AddComponent<Image>();
        img.color = color;
        return img;
    }

    static TMP_Text CrearTexto(Transform padre, string nombre, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, float fontSize, TextAlignmentOptions align)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = anchorMin;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.fontSize = fontSize;
        tmp.alignment = align;
        tmp.color = Color.white;
        return tmp;
    }
}
