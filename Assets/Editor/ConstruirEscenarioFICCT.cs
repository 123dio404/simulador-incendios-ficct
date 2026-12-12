using System.Collections.Generic;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Constructor automático del edificio FICCT (4 pisos):
// - Pasillos largos blancos con piso gris claro, luces LED en fila, ventanas altas y puertas de vidrio al fondo.
// - Caja de escaleras en U con peldaños visuales, descansos intermedios, ventanal y pasamanos oscuros.
// - Aulas con pizarrón y pupitres, y Laboratorio de computación (Piso 2) con filas de mesas y monitores.
// - Patio exterior como Punto de Encuentro, 2 salidas (Principal y de Emergencia), 27 NPCs, misiones y HUD.
public static class ConstruirEscenarioFICCT
{
    const float AlturaPiso = 3.5f;
    const float XMin = -14f;
    const float XHallEsc = 10f;     // Donde termina el pasillo y empieza el hall de escaleras
    const float XEscInicio = 13f;   // Donde inician los tramos de escalera
    const float XEscFin = 17.5f;    // Donde termina el tramo y empieza el descanso intermedio
    const float XMaxEsc = 20f;      // Pared Este de la caja de escaleras
    const float ZMin = -9f;
    const float ZMax = 9f;

    [MenuItem("FICCT/Construir Escenario FICCT Completo")]
    public static void Construir()
    {
        Scene escena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        escena.name = "FICCT";

        // Luz solar
        Light sol = Object.FindAnyObjectByType<Light>();
        if (sol != null)
        {
            sol.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
            sol.intensity = 1.0f;
        }

        // Materiales acordes a las referencias reales de la FICCT
        Material matPiso = CargarOCrearMaterial("Assets/Materiales/Mat_Piso_FICCT.mat", new Color(0.76f, 0.77f, 0.78f), false, 0.45f);
        Material matPared = CargarOCrearMaterial("Assets/Materiales/Mat_Pared_FICCT.mat", new Color(0.95f, 0.95f, 0.94f), false, 0.15f);
        Material matTecho = CargarOCrearMaterial("Assets/Materiales/Mat_Techo_FICCT.mat", new Color(0.97f, 0.97f, 0.97f), false, 0.1f);
        Material matEscalon = CargarOCrearMaterial("Assets/Materiales/Mat_Escalon_FICCT.mat", new Color(0.62f, 0.62f, 0.63f), false, 0.25f);
        Material matPasamanos = CargarOCrearMaterial("Assets/Materiales/Mat_Pasamanos.mat", new Color(0.28f, 0.18f, 0.14f), false, 0.35f);
        Material matVidrio = CargarOCrearMaterial("Assets/Materiales/Mat_Vidrio_FICCT.mat", new Color(0.72f, 0.85f, 0.92f), false, 0.8f);
        Material matMarco = CargarOCrearMaterial("Assets/Materiales/Mat_Marco.mat", new Color(0.65f, 0.68f, 0.70f), false, 0.5f);
        Material matLed = CargarOCrearMaterial("Assets/Materiales/Mat_LuzLED.mat", Color.white, true, 0.2f);
        Material matCortinaAzul = CargarOCrearMaterial("Assets/Materiales/Mat_CortinaAzul.mat", new Color(0.10f, 0.20f, 0.42f), false, 0.1f);
        Material matMesaLab = CargarOCrearMaterial("Assets/Materiales/Mat_MesaLab.mat", new Color(0.90f, 0.91f, 0.92f), false, 0.25f);
        Material matBordeAzul = CargarOCrearMaterial("Assets/Materiales/Mat_BordeAzul.mat", new Color(0.15f, 0.35f, 0.72f), false, 0.3f);
        Material matMonitor = CargarOCrearMaterial("Assets/Materiales/Mat_Monitor.mat", new Color(0.94f, 0.95f, 0.96f), false, 0.6f);
        Material matPizarra = CargarOCrearMaterial("Assets/Materiales/Mat_Pizarra.mat", new Color(0.96f, 0.97f, 0.98f), false, 0.7f);
        Material matPatio = CargarOCrearMaterial("Assets/Materiales/Mat_Patio_Ladrillo.mat", new Color(0.64f, 0.34f, 0.24f), false, 0.15f);
        Material matColumnaGris = CargarOCrearMaterial("Assets/Materiales/Mat_ColumnaGris.mat", new Color(0.32f, 0.34f, 0.36f), false, 0.2f);
        Material matMaderaBanca = CargarOCrearMaterial("Assets/Materiales/Mat_MaderaBanca.mat", new Color(0.38f, 0.22f, 0.12f), false, 0.3f);
        Material matRampaVerde = CargarOCrearMaterial("Assets/Materiales/Mat_RampaVerde.mat", new Color(0.18f, 0.45f, 0.26f), false, 0.2f);
        Material matCesped = CargarOCrearMaterial("Assets/Materiales/Mat_Cesped.mat", new Color(0.24f, 0.46f, 0.24f), false, 0.1f);
        Material matSalida = CargarOCrearMaterial("Assets/Materiales/Mat_Salida.mat", new Color(0.12f, 0.82f, 0.30f), true, 0.2f);
        Material matAtrapada = CargarOCrearMaterial("Assets/Materiales/Mat_PersonaAtrapada.mat", new Color(0.95f, 0.42f, 0.1f));
        Material matDesorientada = CargarOCrearMaterial("Assets/Materiales/Mat_PersonaDesorientada.mat", new Color(0.92f, 0.78f, 0.12f));
        Material matSenal = CargarOCrearMaterial("Assets/Materiales/Mat_SenalEmergencia.mat", new Color(0.1f, 0.85f, 0.25f), true);

        // Si ya existe el Shader Graph de señalización, usarlo en Mat_SenalEmergencia
        Shader sgSenal = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Shaders/SG_SenalSalida.shadergraph");
        if (sgSenal != null && matSenal != null)
        {
            matSenal.shader = sgSenal;
            EditorUtility.SetDirty(matSenal);
        }

        GameObject rootEdificio = new GameObject("Edificio_FICCT");
        GameObject rootNavegable = new GameObject("Superficie_NavMesh");
        rootNavegable.transform.SetParent(rootEdificio.transform);

        // 1. Patio exterior (al Oeste frente a la salida principal y conectado al Sur por la salida de emergencia)
        CrearCaja(rootNavegable.transform, "Patio_Oeste", new Vector3(-25f, -0.25f, -4f), new Vector3(22f, 0.5f, 34f), matPatio);
        CrearCaja(rootNavegable.transform, "Patio_Sur", new Vector3(3f, -0.25f, -15f), new Vector3(34f, 0.5f, 12f), matPatio);
        // Áreas verdes decorativas en el patio
        CrearCaja(rootEdificio.transform, "Jardin_Norte", new Vector3(-28f, -0.02f, 9f), new Vector3(12f, 0.1f, 6f), matCesped, false);
        CrearCaja(rootEdificio.transform, "Jardin_Sur", new Vector3(10f, -0.02f, -18f), new Vector3(12f, 0.1f, 4f), matCesped, false);

        // Muros perimetrales del patio para evitar salir del escenario
        CrearCaja(rootEdificio.transform, "Cerco_Oeste", new Vector3(-36f, 1.2f, -4f), new Vector3(0.4f, 2.4f, 34f), matPared);
        CrearCaja(rootEdificio.transform, "Cerco_Norte", new Vector3(-25f, 1.2f, 13f), new Vector3(22f, 2.4f, 0.4f), matPared);
        CrearCaja(rootEdificio.transform, "Cerco_Sur", new Vector3(-8f, 1.2f, -21f), new Vector3(56f, 2.4f, 0.4f), matPared);
        CrearCaja(rootEdificio.transform, "Cerco_Este", new Vector3(20f, 1.2f, -15f), new Vector3(0.4f, 2.4f, 12f), matPared);

        // Punto de Encuentro en el Patio (visible al fondo de las puertas de vidrio)
        GameObject puntoEncuentroGO = new GameObject("PuntoEncuentro_Patio");
        puntoEncuentroGO.transform.position = new Vector3(-25f, 0f, 0f);
        BoxCollider colZona = puntoEncuentroGO.AddComponent<BoxCollider>();
        colZona.isTrigger = true;
        colZona.size = new Vector3(8f, 4f, 8f);
        colZona.center = new Vector3(0f, 2f, 0f);
        puntoEncuentroGO.AddComponent<ZonaSegura>();

        CrearCaja(puntoEncuentroGO.transform, "Marcador_PuntoEncuentro", new Vector3(-25f, 0.04f, 0f), new Vector3(6f, 0.08f, 6f), matSalida, false);

        // Waypoint intermedio para salida de emergencia (Sur)
        GameObject waypointSalidaEmergencia = new GameObject("Waypoint_SalidaEmergencia");
        waypointSalidaEmergencia.transform.position = new Vector3(-2f, 0f, -13f);

        List<Light> lucesNormales = new List<Light>();
        List<Light> lucesEmergencia = new List<Light>();
        List<Transform[]> waypointsPorPiso = new List<Transform[]>();

        // 2. Construir los 4 pisos de la FICCT
        for (int p = 0; p < 4; p++)
        {
            float y = p * AlturaPiso;
            GameObject pisoGO = new GameObject($"Piso_{p + 1}");
            pisoGO.transform.SetParent(rootNavegable.transform);

            // Losa principal del cuerpo de aulas y pasillo (X: -14 a +10, Z: -9 a +9)
            CrearCaja(pisoGO.transform, $"Losa_Principal_P{p + 1}", new Vector3(-2f, y - 0.15f, 0f), new Vector3(24f, 0.3f, 18f), matPiso);

            // Hall de escaleras (descanso Oeste en cada piso: X: +10 a +13, Z: -4.5 a +4.5)
            CrearCaja(pisoGO.transform, $"Hall_Escaleras_P{p + 1}", new Vector3(11.5f, y - 0.15f, 0f), new Vector3(3f, 0.3f, 9f), matPiso);
            // Piso debajo de escalera solo en Planta Baja
            if (p == 0)
            {
                CrearCaja(pisoGO.transform, "Losa_Base_Escalera", new Vector3(16.5f, y - 0.15f, 0f), new Vector3(7f, 0.3f, 9f), matPiso);
            }

            // Cielo raso del piso (sobre el pasillo y aulas, no tapa el hueco de escalera)
            CrearCaja(rootEdificio.transform, $"Techo_P{p + 1}", new Vector3(-2f, y + AlturaPiso - 0.06f, 0f), new Vector3(24f, 0.12f, 18f), matTecho, false);

            // Paredes exteriores del cuerpo principal
            // Norte (Z = +9)
            CrearCaja(pisoGO.transform, $"Pared_Norte_P{p + 1}", new Vector3(-2f, y + AlturaPiso * 0.5f, ZMax), new Vector3(24f, AlturaPiso, 0.3f), matPared);

            if (p == 0)
            {
                // PLANTA BAJA ABIERTA ESTILO FICCT (fotos de referencia):
                // Galería abierta al Sur con fila de columnas blancas hacia el patio de ladrillo
                for (float xc = -13.5f; xc <= 9.5f; xc += 5.75f)
                {
                    CrearCaja(pisoGO.transform, $"Columna_Sur_PB_{xc:0}", new Vector3(xc, y + AlturaPiso * 0.5f, ZMin + 0.35f), new Vector3(0.65f, AlturaPiso, 0.65f), matPared);
                }
                // Columnas interiores de la galería (como en foto 3)
                CrearCaja(pisoGO.transform, "Columna_Int_PB_1", new Vector3(-6f, y + AlturaPiso * 0.5f, -3.5f), new Vector3(0.65f, AlturaPiso, 0.65f), matPared);
                CrearCaja(pisoGO.transform, "Columna_Int_PB_2", new Vector3(2f, y + AlturaPiso * 0.5f, -3.5f), new Vector3(0.65f, AlturaPiso, 0.65f), matPared);

                // Bloque gris de carteleras en el hall abierto (foto 3)
                CrearCaja(pisoGO.transform, "Muro_Carteleras_PB", new Vector3(6.5f, y + 1.5f, -4.5f), new Vector3(2.4f, 3.0f, 0.4f), matColumnaGris);

                // Bancas largas de madera en la planta baja abierta (fotos 2, 3 y 5)
                CrearBancaMadera(rootEdificio.transform, "Banca_PB_1", new Vector3(-9.5f, y, -5.8f), matMaderaBanca, matMarco);
                CrearBancaMadera(rootEdificio.transform, "Banca_PB_2", new Vector3(-2.5f, y, -5.8f), matMaderaBanca, matMarco);
                CrearBancaMadera(rootEdificio.transform, "Banca_PB_3", new Vector3(3.0f, y, -6.5f), matMaderaBanca, matMarco);

                // Acceso principal Oeste (foto 5): 2 columnas gris oscuro + rampa verde hacia el patio de ladrillo
                CrearCaja(pisoGO.transform, "Columna_Gris_Norte", new Vector3(XMin, y + AlturaPiso * 0.5f, 2.3f), new Vector3(0.9f, AlturaPiso, 0.9f), matColumnaGris);
                CrearCaja(pisoGO.transform, "Columna_Gris_Sur", new Vector3(XMin, y + AlturaPiso * 0.5f, -2.3f), new Vector3(0.9f, AlturaPiso, 0.9f), matColumnaGris);
                CrearCaja(pisoGO.transform, "Pared_Oeste_Norte_P1", new Vector3(XMin, y + AlturaPiso * 0.5f, 5.8f), new Vector3(0.3f, AlturaPiso, 6.2f), matPared);
                // Rampa verde de acceso entre las columnas gris oscuro (foto 5)
                CrearCaja(pisoGO.transform, "Rampa_Verde_Acceso", new Vector3(XMin - 1.3f, 0.02f, 0f), new Vector3(2.6f, 0.06f, 3.6f), matRampaVerde);
            }
            else
            {
                // PISOS SUPERIORES (2, 3 y 4): cerrados con pasillo largo y aulas a ambos costados
                CrearCaja(pisoGO.transform, $"Pared_Sur_P{p + 1}", new Vector3(-2f, y + AlturaPiso * 0.5f, ZMin), new Vector3(24f, AlturaPiso, 0.3f), matPared);
                CrearCaja(pisoGO.transform, $"Pared_Oeste_Sur_P{p + 1}", new Vector3(XMin, y + AlturaPiso * 0.5f, -5.5f), new Vector3(0.3f, AlturaPiso, 7f), matPared);
                CrearCaja(pisoGO.transform, $"Pared_Oeste_Norte_P{p + 1}", new Vector3(XMin, y + AlturaPiso * 0.5f, 5.5f), new Vector3(0.3f, AlturaPiso, 7f), matPared);
                // Ventanal luminoso al final del pasillo en pisos superiores
                CrearCaja(pisoGO.transform, $"Antepecho_Oeste_P{p + 1}", new Vector3(XMin, y + 0.6f, 0f), new Vector3(0.3f, 1.2f, 4f), matPared);
                CrearCaja(pisoGO.transform, $"Ventanal_Oeste_P{p + 1}", new Vector3(XMin, y + 2.35f, 0f), new Vector3(0.15f, 2.3f, 4f), matVidrio);
            }

            // Pared Este del cuerpo principal (X = +10): deja abertura central de 4.4m hacia el Hall de Escaleras (Z: -2.2 a +2.2)
            CrearCaja(pisoGO.transform, $"Pared_Este_Norte_P{p + 1}", new Vector3(XHallEsc, y + AlturaPiso * 0.5f, 5.6f), new Vector3(0.3f, AlturaPiso, 6.8f), matPared);
            if (p > 0)
            {
                CrearCaja(pisoGO.transform, $"Pared_Este_Sur_P{p + 1}", new Vector3(XHallEsc, y + AlturaPiso * 0.5f, -5.6f), new Vector3(0.3f, AlturaPiso, 6.8f), matPared);
            }

            // Paredes de la caja de escaleras (X: +10 a +20, Z: -4.5 a +4.5)
            CrearCaja(pisoGO.transform, $"CajaEsc_Norte_P{p + 1}", new Vector3(15f, y + AlturaPiso * 0.5f, 4.5f), new Vector3(10f, AlturaPiso, 0.3f), matPared);
            CrearCaja(pisoGO.transform, $"CajaEsc_Sur_P{p + 1}", new Vector3(15f, y + AlturaPiso * 0.5f, -4.5f), new Vector3(10f, AlturaPiso, 0.3f), matPared);
            // Pared Este de la caja de escaleras con gran ventanal (como en la foto 2)
            CrearCaja(pisoGO.transform, $"CajaEsc_Este_Inf_P{p + 1}", new Vector3(XMaxEsc, y + 0.6f, 0f), new Vector3(0.3f, 1.2f, 9f), matPared);
            CrearCaja(pisoGO.transform, $"CajaEsc_Este_Vidrio_P{p + 1}", new Vector3(XMaxEsc, y + 2.35f, 0f), new Vector3(0.12f, 2.3f, 8.6f), matVidrio);

            // Divisiones internas de aulas:
            // Norte (Z: +2 a +9) tiene aulas en los 4 pisos
            CrearCaja(pisoGO.transform, $"Div_Norte_P{p + 1}", new Vector3(-2f, y + AlturaPiso * 0.5f, 5.5f), new Vector3(0.25f, AlturaPiso, 7f), matPared);
            ConstruirParedPasilloConVentanas(pisoGO.transform, rootEdificio.transform, $"Pasillo_Norte_P{p + 1}", y, 2f, matPared, matVidrio, matMarco);

            // Sur (Z: -9 a -2) tiene aulas solo en los pisos superiores (en Planta Baja es galería abierta)
            if (p > 0)
            {
                CrearCaja(pisoGO.transform, $"Div_Sur_P{p + 1}", new Vector3(-2f, y + AlturaPiso * 0.5f, -5.5f), new Vector3(0.25f, AlturaPiso, 7f), matPared);
                ConstruirParedPasilloConVentanas(pisoGO.transform, rootEdificio.transform, $"Pasillo_Sur_P{p + 1}", y, -2f, matPared, matVidrio, matMarco);
            }

            // Amoblamiento sencillo de aulas y Laboratorio FICCT (Piso 2, Noroeste: X -14..-2, Z +2..+9)
            if (p == 1)
            {
                ConstruirLaboratorioFICCT(rootEdificio.transform, y, matMesaLab, matBordeAzul, matMonitor, matPizarra, matCortinaAzul);
            }
            else
            {
                // Pizarra blanca en las aulas
                CrearCaja(rootEdificio.transform, $"Pizarra_NO_P{p + 1}", new Vector3(-13.8f, y + 1.6f, 5.5f), new Vector3(0.08f, 1.2f, 3.6f), matPizarra, false);
            }
            CrearCaja(rootEdificio.transform, $"Pizarra_NE_P{p + 1}", new Vector3(9.8f, y + 1.6f, 5.5f), new Vector3(0.08f, 1.2f, 3.6f), matPizarra, false);
            if (p > 0)
            {
                CrearCaja(rootEdificio.transform, $"Pizarra_SO_P{p + 1}", new Vector3(-13.8f, y + 1.6f, -5.5f), new Vector3(0.08f, 1.2f, 3.6f), matPizarra, false);
            }

            // Escalera en U entre piso p y piso p+1 (fotos 2, 3 y 4)
            if (p < 3)
            {
                ConstruirEscaleraEnU(pisoGO.transform, rootEdificio.transform, p, y, matPiso, matEscalon, matPared, matPasamanos);
            }

            // Fila de tubos LED en el techo del pasillo (foto 1) + luces normales y luces de emergencia
            for (float xLed = -11f; xLed <= 8f; xLed += 6.3f)
            {
                CrearCaja(rootEdificio.transform, $"TuboLED_P{p + 1}_{xLed:0}", new Vector3(xLed, y + AlturaPiso - 0.14f, 0f), new Vector3(1.4f, 0.06f, 0.18f), matLed, false);
                Light lNormal = CrearLuz($"LuzNormal_P{p + 1}_{xLed:0}", rootEdificio.transform, new Vector3(xLed, y + 3.1f, 0f), new Color(0.96f, 0.98f, 1f), 1.8f, 12f, true);
                lucesNormales.Add(lNormal);
            }
            Light lEsc = CrearLuz($"LuzNormal_Esc_P{p + 1}", rootEdificio.transform, new Vector3(15f, y + 3.1f, 0f), new Color(0.96f, 0.98f, 1f), 1.8f, 12f, true);
            lucesNormales.Add(lEsc);

            Light lEmergOeste = CrearLuz($"LuzEmergencia_Oeste_P{p + 1}", rootEdificio.transform, new Vector3(-7f, y + 3.0f, 0f), new Color(1f, 0.12f, 0.08f), 0f, 14f, false);
            Light lEmergEste = CrearLuz($"LuzEmergencia_Este_P{p + 1}", rootEdificio.transform, new Vector3(5f, y + 3.0f, 0f), new Color(1f, 0.12f, 0.08f), 0f, 14f, false);
            lucesEmergencia.Add(lEmergOeste);
            lucesEmergencia.Add(lEmergEste);

            // Waypoints de actividad previa en pasillos y aulas
            Transform wpRoot = new GameObject($"Waypoints_P{p + 1}").transform;
            wpRoot.SetParent(rootEdificio.transform);
            Transform[] wps = new Transform[]
            {
                CrearPunto(wpRoot, $"WP_PasilloOeste_P{p + 1}", new Vector3(-9f, y, 0f)),
                CrearPunto(wpRoot, $"WP_PasilloCentro_P{p + 1}", new Vector3(-1f, y, 0f)),
                CrearPunto(wpRoot, $"WP_PasilloEste_P{p + 1}", new Vector3(7f, y, 0f)),
                CrearPunto(wpRoot, $"WP_AulaNO_P{p + 1}", new Vector3(-8f, y, 5.2f)),
                CrearPunto(wpRoot, $"WP_AulaNE_P{p + 1}", new Vector3(4f, y, 5.2f)),
                CrearPunto(wpRoot, $"WP_AulaSO_P{p + 1}", new Vector3(-8f, y, -5.2f)),
                CrearPunto(wpRoot, $"WP_AulaSE_P{p + 1}", new Vector3(4f, y, -5.2f)),
            };
            waypointsPorPiso.Add(wps);
        }

        // Techo final del edificio y caja de escaleras
        CrearCaja(rootEdificio.transform, "Techo_CajaEscaleras", new Vector3(15f, 4 * AlturaPiso, 0f), new Vector3(10.4f, 0.3f, 9.4f), matPared);

        // 3. Bake automático del NavMesh (con ángulo máximo 45° para las rampas suaves de la escalera en U)
        NavMeshSurface superficie = rootNavegable.AddComponent<NavMeshSurface>();
        superficie.collectObjects = CollectObjects.Children;
        superficie.BuildNavMesh();

        // 4. Jugador (inicia en el pasillo largo de Planta Baja mirando hacia las puertas de vidrio)
        GameObject jugador = CrearJugador(new Vector3(4f, 0.1f, 0f), new Vector3(0f, -90f, 0f), out ControladorPrimeraPersona ctrlJugador, out SaludJugador saludJugador, out InteractorJugador interactorJugador);
        LimiteEscenario limite = jugador.AddComponent<LimiteEscenario>();
        limite.Configurar(ctrlJugador, new Bounds(new Vector3(-6f, 6f, -4f), new Vector3(70f, 26f, 50f)));

        // 5. Señales de salida con Shader Graph
        SenalSalida senalPrincipal = CrearSenalSalida(rootEdificio.transform, "Senal_SalidaPrincipal", new Vector3(-13.75f, 2.75f, 0f), new Vector3(0f, 90f, 0f), matSenal);
        SenalSalida senalEmergencia = CrearSenalSalida(rootEdificio.transform, "Senal_SalidaEmergencia", new Vector3(-2f, 2.75f, -8.75f), Vector3.zero, matSenal);
        SenalSalida senalEscP2 = CrearSenalSalida(rootEdificio.transform, "Senal_Escalera_P2", new Vector3(9.8f, AlturaPiso + 2.75f, 0f), new Vector3(0f, -90f, 0f), matSenal);
        SenalSalida senalEscP3 = CrearSenalSalida(rootEdificio.transform, "Senal_Escalera_P3", new Vector3(9.8f, 2 * AlturaPiso + 2.75f, 0f), new Vector3(0f, -90f, 0f), matSenal);

        // 6. Fuego, propagación y humo
        GameObject prefabFuego = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Fuego.prefab");
        List<Fuego> focosIniciales = new List<Fuego>();
        List<Fuego> focosPropagacion = new List<Fuego>();
        List<ZonaHumo> zonasHumo = new List<ZonaHumo>();

        // Fuegos pequeños (apagables con extintor)
        focosIniciales.Add(CrearFuego(prefabFuego, rootEdificio.transform, "Fuego_Pequeno_P1", new Vector3(-5f, 0f, 0.6f), true));
        focosIniciales.Add(CrearFuego(prefabFuego, rootEdificio.transform, "Fuego_Pequeno_Lab_P2", new Vector3(-7f, AlturaPiso, 4.2f), true));
        // Fuego grande inicial (no apagable)
        focosIniciales.Add(CrearFuego(prefabFuego, rootEdificio.transform, "Fuego_Grande_Aula302", new Vector3(4f, 2 * AlturaPiso, -5f), false));

        // Fuegos de propagación progresiva
        focosPropagacion.Add(CrearFuego(prefabFuego, rootEdificio.transform, "Fuego_Prop_P2_Pasillo", new Vector3(1f, AlturaPiso, 0f), true));
        focosPropagacion.Add(CrearFuego(prefabFuego, rootEdificio.transform, "Fuego_Prop_P3_Pasillo", new Vector3(-4f, 2 * AlturaPiso, 0f), false));
        focosPropagacion.Add(CrearFuego(prefabFuego, rootEdificio.transform, "Fuego_Prop_P4_Pasillo", new Vector3(2f, 3 * AlturaPiso, 0f), false));

        // Zonas de humo denso (más daño de pie que agachado)
        zonasHumo.Add(CrearZonaHumo(rootEdificio.transform, "ZonaHumo_Lab_P2", new Vector3(-7f, AlturaPiso + 1.2f, 4f), new Vector3(10f, 2.5f, 6f)));
        zonasHumo.Add(CrearZonaHumo(rootEdificio.transform, "ZonaHumo_Pasillo_P3", new Vector3(-1f, 2 * AlturaPiso + 1.2f, 0f), new Vector3(14f, 2.5f, 3.6f)));

        // 7. Ruta bloqueada (Salida Principal al fondo del pasillo bloqueada tras 20s)
        RutaBloqueada rutaBloqueada = CrearRutaBloqueada(rootEdificio.transform, new Vector3(-14.2f, 0f, 0f), new Vector3(1.8f, 3f, 3.8f), prefabFuego, senalPrincipal);

        // 8. Extintores (en pasillo Piso 1 y Piso 2)
        CrearExtintor(rootEdificio.transform, "Extintor_P1", new Vector3(1.5f, 0.9f, 1.6f));
        CrearExtintor(rootEdificio.transform, "Extintor_P2", new Vector3(1.5f, AlturaPiso + 0.9f, 1.6f));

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

        // 10. Misiones extra: Pulsador de Alarma (Piso 1, pared Norte del hall abierto) y Puerta Cortafuego (Piso 2)
        CrearPulsadorAlarma(rootEdificio.transform, new Vector3(0.5f, 1.35f, 1.8f), gestorEmergencia);
        CrearPuertaCortafuego(rootEdificio.transform, new Vector3(-2f, AlturaPiso, 0f), propagador, new ZonaHumo[] { zonasHumo[0] });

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
                Vector3 posSpawn = wps[i % wps.Length].position + new Vector3((i % 2 == 0 ? 0.5f : -0.5f), 0f, 0.35f);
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

        // 3 Personas atrapadas: Laboratorio (Piso 2), Aula 301 (Piso 3) y Aula 401 (Piso 4)
        CrearPersonaAtrapada(prefabPersona, rootPersonas, "Atrapada_1_Lab_P2", new Vector3(-8f, AlturaPiso, 4.5f), puntoEncuentroGO.transform, matAtrapada);
        CrearPersonaAtrapada(prefabPersona, rootPersonas, "Atrapada_2_Aula301_P3", new Vector3(-8f, 2 * AlturaPiso, 5.5f), puntoEncuentroGO.transform, matAtrapada);
        CrearPersonaAtrapada(prefabPersona, rootPersonas, "Atrapada_3_Aula401_P4", new Vector3(4f, 3 * AlturaPiso, 5.5f), puntoEncuentroGO.transform, matAtrapada);

        // 12. HUD y Pantalla de Resultados
        GestorSimulacro gestorSimulacro = gestoresGO.AddComponent<GestorSimulacro>();
        CrearHUDyResultados(ctrlJugador, saludJugador, interactorJugador, gestorSimulacro, rutaBloqueada);

        // 13. Conectar eventos persistentes al iniciar la emergencia
        UnityEvent evento = new UnityEvent();
        UnityEventTools.AddPersistentListener(evento, gestorSimulacro.AlIniciarEmergencia);
        UnityEventTools.AddPersistentListener(evento, lucesAlarma.Activar);
        UnityEventTools.AddPersistentListener(evento, humoAmbiente.Activar);
        UnityEventTools.AddPersistentListener(evento, propagador.IniciarPropagacion);
        UnityEventTools.AddPersistentListener(evento, audioAlarma.Play);
        UnityEventTools.AddPersistentListener(evento, senalPrincipal.ActivarEmergencia);
        UnityEventTools.AddPersistentListener(evento, senalEmergencia.ActivarEmergencia);
        UnityEventTools.AddPersistentListener(evento, senalEscP2.ActivarEmergencia);
        UnityEventTools.AddPersistentListener(evento, senalEscP3.ActivarEmergencia);

        foreach (PersonaEvacuando pe in personasNormales)
        {
            UnityEventTools.AddPersistentListener(evento, pe.Evacuar);
        }

        gestorEmergencia.Configurar(18f, evento);
        EditorUtility.SetDirty(gestorEmergencia);
        EditorSceneManager.SaveScene(escena, "Assets/Scenes/FICCT.unity");

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/FICCT.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Escenario.unity", true)
        };

        AssetDatabase.SaveAssets();
        Debug.Log("¡Escenario FICCT rediseñado construido en Assets/Scenes/FICCT.unity!");
    }

    static void CrearBancaMadera(Transform padre, string nombre, Vector3 pos, Material matMadera, Material matMetal)
    {
        GameObject banca = new GameObject(nombre);
        banca.transform.SetParent(padre);
        banca.transform.position = pos;
        // Asiento de madera (2.6m x 0.65m)
        CrearCaja(banca.transform, "Asiento", pos + new Vector3(0f, 0.45f, 0f), new Vector3(2.6f, 0.08f, 0.65f), matMadera);
        // Patas metálicas
        CrearCaja(banca.transform, "Pata_Izq", pos + new Vector3(-1.05f, 0.22f, 0f), new Vector3(0.08f, 0.44f, 0.55f), matMetal, false);
        CrearCaja(banca.transform, "Pata_Der", pos + new Vector3(1.05f, 0.22f, 0f), new Vector3(0.08f, 0.44f, 0.55f), matMetal, false);
    }

    static void ConstruirParedPasilloConVentanas(Transform padreCol, Transform padreDeco, string nombre, float y, float z, Material matPared, Material matVidrio, Material matMarco)
    {
        // Puerta 1 en X = -8 (hueco -9.1 a -6.9), Puerta 2 en X = +4 (hueco +2.9 a +5.1)
        // Tramo A: X -14 a -9.1 (ancho 4.9)
        CrearCaja(padreCol, $"{nombre}_TramoA", new Vector3(-11.55f, y + AlturaPiso * 0.5f, z), new Vector3(4.9f, AlturaPiso, 0.25f), matPared);
        // Tramo B: X -6.9 a +2.9 (ancho 9.8)
        CrearCaja(padreCol, $"{nombre}_TramoB", new Vector3(-2.0f, y + AlturaPiso * 0.5f, z), new Vector3(9.8f, AlturaPiso, 0.25f), matPared);
        // Tramo C: X +5.1 a +10.0 (ancho 4.9)
        CrearCaja(padreCol, $"{nombre}_TramoC", new Vector3(7.55f, y + AlturaPiso * 0.5f, z), new Vector3(4.9f, AlturaPiso, 0.25f), matPared);

        // Dinteles sobre las dos puertas
        CrearCaja(padreCol, $"{nombre}_Dintel1", new Vector3(-8f, y + 2.95f, z), new Vector3(2.2f, 1.1f, 0.25f), matPared);
        CrearCaja(padreCol, $"{nombre}_Dintel2", new Vector3(4f, y + 2.95f, z), new Vector3(2.2f, 1.1f, 0.25f), matPared);

        // Ventanas altas rectangulares hacia las aulas (como en fotos 1 y 5)
        float[] xsVentana = new[] { -11.5f, -4.5f, 0.5f, 7.5f };
        foreach (float xv in xsVentana)
        {
            CrearCaja(padreDeco, $"{nombre}_Ventana_{xv:0}", new Vector3(xv, y + 2.45f, z), new Vector3(2.6f, 0.72f, 0.28f), matMarco, false);
            CrearCaja(padreDeco, $"{nombre}_Vidrio_{xv:0}", new Vector3(xv, y + 2.45f, z), new Vector3(2.4f, 0.56f, 0.30f), matVidrio, false);
        }
    }

    static void ConstruirEscaleraEnU(Transform padreNav, Transform padreDeco, int p, float y, Material matPiso, Material matEscalon, Material matPared, Material matPasamanos)
    {
        float yMedio = y + AlturaPiso * 0.5f;
        float yArriba = y + AlturaPiso;

        // Descanso intermedio (Este: X 17.5 a 20.0, Z -4.3 a +4.3)
        CrearCaja(padreNav, $"Descanso_Intermedio_P{p + 1}", new Vector3(18.75f, yMedio - 0.15f, 0f), new Vector3(2.5f, 0.3f, 8.6f), matPiso);

        // Muro central separador entre tramo de subida y tramo de bajada (X 13 a 17.5, Z = 0)
        CrearCaja(padreNav, $"Muro_Central_Esc_P{p + 1}", new Vector3(15.25f, y + AlturaPiso * 0.5f, 0f), new Vector3(4.5f, AlturaPiso, 0.25f), matPared);

        // Tramo 1 (Sur, Z: -4.2 a -0.2, ancho 4.0): sube de X=13 (y) a X=17.5 (yMedio)
        ConstruirTramoEscalera(padreNav, padreDeco, $"Tramo1_P{p + 1}", new Vector3(XEscInicio, y, -2.2f), new Vector3(XEscFin, yMedio, -2.2f), 3.8f, matEscalon, matPasamanos);

        // Tramo 2 (Norte, Z: +0.2 a +4.2, ancho 4.0): sube de X=17.5 (yMedio) a X=13 (yArriba)
        ConstruirTramoEscalera(padreNav, padreDeco, $"Tramo2_P{p + 1}", new Vector3(XEscFin, yMedio, 2.2f), new Vector3(XEscInicio, yArriba, 2.2f), 3.8f, matEscalon, matPasamanos);
    }

    static void ConstruirTramoEscalera(Transform padreNav, Transform padreDeco, string nombre, Vector3 inicio, Vector3 fin, float ancho, Material matEscalon, Material matPasamanos)
    {
        // Rampa invisible suave para NavMesh y CharacterController (sin saltos)
        Vector3 centro = (inicio + fin) * 0.5f;
        float largo = Vector3.Distance(inicio, fin);
        GameObject rampa = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rampa.name = $"{nombre}_RampaNav";
        rampa.transform.SetParent(padreNav);
        rampa.transform.position = centro - new Vector3(0f, 0.12f, 0f);
        rampa.transform.LookAt(fin - new Vector3(0f, 0.12f, 0f));
        rampa.transform.localScale = new Vector3(ancho, 0.24f, largo + 0.2f);
        rampa.GetComponent<Renderer>().enabled = false;

        // 10 peldaños visuales (sin collider) para aspecto real de escalera
        int peldanos = 10;
        float pasoY = (fin.y - inicio.y) / peldanos;
        float pasoX = (fin.x - inicio.x) / peldanos;
        for (int i = 0; i < peldanos; i++)
        {
            float px = inicio.x + pasoX * (i + 0.5f);
            float py = inicio.y + pasoY * (i + 0.5f);
            CrearCaja(padreDeco, $"{nombre}_Peldano_{i}", new Vector3(px, py - 0.04f, inicio.z), new Vector3(Mathf.Abs(pasoX) + 0.04f, pasoY + 0.08f, ancho), matEscalon, false);
        }

        // Pasamanos marrón en el muro lateral (foto 2 y 4)
        float zPasamanos = inicio.z < 0f ? -4.25f : 4.25f;
        GameObject pasamanos = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pasamanos.name = $"{nombre}_Pasamanos";
        pasamanos.transform.SetParent(padreDeco);
        pasamanos.transform.position = new Vector3(centro.x, centro.y + 0.95f, zPasamanos);
        pasamanos.transform.LookAt(new Vector3(fin.x, fin.y + 0.95f, zPasamanos));
        pasamanos.transform.localScale = new Vector3(0.08f, 0.08f, largo);
        pasamanos.GetComponent<Renderer>().sharedMaterial = matPasamanos;
        Object.DestroyImmediate(pasamanos.GetComponent<Collider>());
    }

    static void ConstruirLaboratorioFICCT(Transform padre, float y, Material matMesa, Material matBorde, Material matMonitor, Material matPizarra, Material matCortina)
    {
        // Pizarrón blanco al frente del laboratorio (Oeste, X = -13.8)
        CrearCaja(padre, "Lab_Pizarra", new Vector3(-13.8f, y + 1.65f, 5.5f), new Vector3(0.08f, 1.25f, 3.6f), matPizarra, false);

        // Cortina azul en la pared exterior Norte (como en la foto 5)
        CrearCaja(padre, "Lab_CortinaAzul", new Vector3(-8f, y + 1.85f, 8.8f), new Vector3(11.4f, 2.8f, 0.12f), matCortina, false);

        // 2 filas de mesas largas con monitores blancos (dejando pasillo amplio para caminar y rescatar)
        float[] xsMesa = new[] { -11.0f, -6.5f };
        float[] zsMesa = new[] { 3.6f, 7.2f };

        foreach (float xm in xsMesa)
        {
            foreach (float zm in zsMesa)
            {
                // Tablero blanco con borde azul
                CrearCaja(padre, $"Lab_Mesa_{xm:0}_{zm:0}", new Vector3(xm, y + 0.74f, zm), new Vector3(2.8f, 0.08f, 0.9f), matMesa);
                CrearCaja(padre, $"Lab_Borde_{xm:0}_{zm:0}", new Vector3(xm, y + 0.70f, zm), new Vector3(2.84f, 0.05f, 0.94f), matBorde, false);
                // Patas
                CrearCaja(padre, $"Lab_PataA_{xm:0}_{zm:0}", new Vector3(xm - 1.25f, y + 0.36f, zm), new Vector3(0.08f, 0.72f, 0.8f), matBorde, false);
                CrearCaja(padre, $"Lab_PataB_{xm:0}_{zm:0}", new Vector3(xm + 1.25f, y + 0.36f, zm), new Vector3(0.08f, 0.72f, 0.8f), matBorde, false);

                // 3 monitores blancos (estilo iMac de la foto 5) sobre cada mesa
                for (int m = -1; m <= 1; m++)
                {
                    CrearCaja(padre, $"Lab_Monitor_{xm:0}_{zm:0}_{m}", new Vector3(xm + m * 0.85f, y + 1.02f, zm), new Vector3(0.55f, 0.38f, 0.04f), matMonitor, false);
                }
            }
        }
    }

    static Material CargarOCrearMaterial(string ruta, Color color, bool emisivo = false, float smoothness = 0.25f)
    {
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (mat != null) return mat;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        mat = new Material(shader);
        mat.SetColor("_BaseColor", color);
        mat.color = color;
        mat.SetFloat("_Smoothness", smoothness);
        if (emisivo)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * 1.6f);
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

    static GameObject CrearJugador(Vector3 pos, Vector3 rot, out ControladorPrimeraPersona ctrl, out SaludJugador salud, out InteractorJugador interactor)
    {
        GameObject jugador = new GameObject("Jugador");
        jugador.transform.position = pos;
        jugador.transform.eulerAngles = rot;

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

        Camera[] cams = Object.FindObjectsByType<Camera>();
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
        go.transform.localScale = esPequeno ? Vector3.one * 0.85f : Vector3.one * 1.85f;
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

    static RutaBloqueada CrearRutaBloqueada(Transform padre, Vector3 pos, Vector3 tamanoObs, GameObject prefabFuego, SenalSalida senal)
    {
        GameObject go = new GameObject("RutaBloqueada_SalidaPrincipal");
        go.transform.SetParent(padre);
        go.transform.position = pos;

        NavMeshObstacle obs = go.AddComponent<NavMeshObstacle>();
        obs.shape = NavMeshObstacleShape.Box;
        obs.size = tamanoObs;
        obs.carving = true;
        obs.enabled = false;

        GameObject visual = CrearCaja(go.transform, "Escombros", pos + new Vector3(0f, 1f, 0f), new Vector3(1.2f, 2f, 3.6f), null);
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

        if (Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject esGO = new GameObject("EventSystem");
            esGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
            esGO.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }

        Image roja = CrearPanel(canvasGO.transform, "PantallaRoja", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.8f, 0f, 0f, 0f));
        roja.raycastTarget = false;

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

        TMP_Text txtTiempo = CrearTexto(canvasGO.transform, "TextoTiempo", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -52f), new Vector2(460f, 30f), 18, TextAlignmentOptions.Left);
        TMP_Text txtMisiones = CrearTexto(canvasGO.transform, "TextoMisiones", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-20f, -20f), new Vector2(360f, 220f), 16, TextAlignmentOptions.TopRight);
        TMP_Text txtPrompt = CrearTexto(canvasGO.transform, "TextoPrompt", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -45f), new Vector2(480f, 40f), 20, TextAlignmentOptions.Center);
        TMP_Text txtAviso = CrearTexto(canvasGO.transform, "TextoAviso", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -95f), new Vector2(720f, 45f), 20, TextAlignmentOptions.Center);
        txtAviso.color = Color.yellow;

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
