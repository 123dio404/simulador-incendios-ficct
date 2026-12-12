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
// - Planta Baja abierta: entrada Oeste con columnas gris oscuro y rampa verde, corte izquierdo con banca horizontal,
//   galería derecha (Sur) abierta con columnas blancas y bancas horizontales, y escalera en U a mano izquierda del pasillo.
// - Al subir la escalera en U (Pisos 2, 3 y 4):
//   * DE FRENTE: Ascensor (puertas metálicas dobles, decorativo / fuera de servicio).
//   * A LA DERECHA (Oeste): Oficinas administrativas (puertas cerradas).
//   * A LA IZQUIERDA (Este): Pasillo largo de aulas y Laboratorio de computación (Piso 2).
// - Partículas con materiales URP (sin manchas rosas), puertas con bisagra y señales con Shader Graph.
public static class ConstruirEscenarioFICCT
{
    const float AlturaPiso = 3.5f;
    const float XMin = -12f;        // Fachada Oeste (entrada principal PB / oficinas pisos superiores)
    const float XEscMin = -3f;      // Inicio X de la caja de escaleras en U
    const float XEscMid = 1.5f;     // Muro central de la escalera
    const float XEscMax = 6f;       // Fin X de la caja de escaleras -> inicio del pasillo largo de aulas
    const float XMax = 22f;         // Fin Este del pasillo largo de aulas
    const float ZMin = -9f;
    const float ZMax = 9f;
    const float ZEscInicio = 4.2f;
    const float ZEscFin = 8.7f;
    const float ZEscMax = 11.2f;

    [MenuItem("FICCT/Construir Escenario FICCT Completo")]
    public static void Construir()
    {
        Scene escena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        escena.name = "FICCT";

        Light sol = Object.FindAnyObjectByType<Light>();
        if (sol != null)
        {
            sol.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
            sol.intensity = 1.0f;
            sol.shadows = LightShadows.Hard;
        }

        // Materiales URP
        Material matPiso = CargarOCrearMaterial("Assets/Materiales/Mat_Piso_FICCT.mat", new Color(0.76f, 0.77f, 0.78f), false, 0.45f);
        Material matPared = CargarOCrearMaterial("Assets/Materiales/Mat_Pared_FICCT.mat", new Color(0.95f, 0.95f, 0.94f), false, 0.15f);
        Material matTecho = CargarOCrearMaterial("Assets/Materiales/Mat_Techo_FICCT.mat", new Color(0.97f, 0.97f, 0.97f), false, 0.1f);
        Material matEscalon = CargarOCrearMaterial("Assets/Materiales/Mat_Escalon_FICCT.mat", new Color(0.62f, 0.62f, 0.63f), false, 0.25f);
        Material matPasamanos = CargarOCrearMaterial("Assets/Materiales/Mat_Pasamanos.mat", new Color(0.28f, 0.18f, 0.14f), false, 0.35f);
        Material matVidrio = CargarOCrearMaterial("Assets/Materiales/Mat_Vidrio_FICCT.mat", new Color(0.72f, 0.85f, 0.92f), false, 0.8f);
        Material matMarco = CargarOCrearMaterial("Assets/Materiales/Mat_Marco.mat", new Color(0.65f, 0.68f, 0.70f), false, 0.5f);
        Material matAscensor = CargarOCrearMaterial("Assets/Materiales/Mat_Ascensor.mat", new Color(0.58f, 0.60f, 0.63f), false, 0.75f);
        Material matPuertaMadera = CargarOCrearMaterial("Assets/Materiales/Mat_PuertaMadera.mat", new Color(0.45f, 0.28f, 0.16f), false, 0.25f);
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
        Material matDecano = CargarOCrearMaterial("Assets/Materiales/Mat_Decano.mat", new Color(0.42f, 0.12f, 0.58f));
        Material matDocente = CargarOCrearMaterial("Assets/Materiales/Mat_Docente.mat", new Color(0.12f, 0.25f, 0.65f));
        Material matAuxiliar = CargarOCrearMaterial("Assets/Materiales/Mat_Auxiliar.mat", new Color(0.10f, 0.58f, 0.52f));
        Material matSenal = CargarOCrearMaterial("Assets/Materiales/Mat_SenalEmergencia.mat", new Color(0.1f, 0.85f, 0.25f), true);

        // Materiales URP para partículas (evita manchas rosas en URP)
        Material matHumoParticula = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materiales/Mat_Humo.mat");
        if (matHumoParticula == null)
        {
            matHumoParticula = CargarOCrearMaterialParticula("Assets/Materiales/Mat_HumoURP.mat", new Color(0.25f, 0.25f, 0.25f, 0.45f));
        }
        Material matEspumaParticula = CargarOCrearMaterialParticula("Assets/Materiales/Mat_EspumaURP.mat", new Color(0.95f, 0.97f, 1f, 0.85f));

        Shader sgSenal = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Shaders/SG_SenalSalida.shadergraph");
        if (sgSenal != null && matSenal != null)
        {
            matSenal.shader = sgSenal;
            matSenal.SetColor("_ColorEstado", new Color(0.1f, 0.85f, 0.25f, 1f));
            EditorUtility.SetDirty(matSenal);
        }

        GameObject rootEdificio = new GameObject("Edificio_FICCT");
        GameObject rootNavegable = new GameObject("Superficie_NavMesh");
        rootNavegable.transform.SetParent(rootEdificio.transform);

        // 1. Patio exterior de ladrillo (Oeste frente a la rampa verde + Sur conectado a la galería abierta)
        CrearCaja(rootNavegable.transform, "Patio_Oeste", new Vector3(-23f, -0.25f, -4f), new Vector3(22f, 0.5f, 34f), matPatio);
        CrearCaja(rootNavegable.transform, "Patio_Sur", new Vector3(5f, -0.25f, -15f), new Vector3(36f, 0.5f, 12f), matPatio);
        CrearCaja(rootEdificio.transform, "Jardin_Norte", new Vector3(-26f, -0.02f, 9f), new Vector3(12f, 0.1f, 6f), matCesped, false);
        CrearCaja(rootEdificio.transform, "Jardin_Sur", new Vector3(12f, -0.02f, -18f), new Vector3(12f, 0.1f, 4f), matCesped, false);

        // Cercos del patio
        CrearCaja(rootEdificio.transform, "Cerco_Oeste", new Vector3(-34f, 1.2f, -4f), new Vector3(0.4f, 2.4f, 34f), matPared);
        CrearCaja(rootEdificio.transform, "Cerco_Norte", new Vector3(-23f, 1.2f, 13f), new Vector3(22f, 2.4f, 0.4f), matPared);
        CrearCaja(rootEdificio.transform, "Cerco_Sur", new Vector3(-5f, 1.2f, -21f), new Vector3(58f, 2.4f, 0.4f), matPared);
        CrearCaja(rootEdificio.transform, "Cerco_Este", new Vector3(23f, 1.2f, -15f), new Vector3(0.4f, 2.4f, 12f), matPared);

        // Punto de Encuentro en el Patio
        GameObject puntoEncuentroGO = new GameObject("PuntoEncuentro_Patio");
        puntoEncuentroGO.transform.position = new Vector3(-23f, 0f, 0f);
        BoxCollider colZona = puntoEncuentroGO.AddComponent<BoxCollider>();
        colZona.isTrigger = true;
        colZona.size = new Vector3(8f, 4f, 8f);
        colZona.center = new Vector3(0f, 2f, 0f);
        puntoEncuentroGO.AddComponent<ZonaSegura>();

        CrearCaja(puntoEncuentroGO.transform, "Marcador_PuntoEncuentro", new Vector3(-23f, 0.04f, 0f), new Vector3(6f, 0.08f, 6f), matSalida, false);

        // Waypoint intermedio para salida de emergencia (Sur)
        GameObject waypointSalidaEmergencia = new GameObject("Waypoint_SalidaEmergencia");
        waypointSalidaEmergencia.transform.position = new Vector3(2f, 0f, -13f);

        List<Light> lucesNormales = new List<Light>();
        List<Light> lucesEmergencia = new List<Light>();
        List<Transform[]> waypointsPorPiso = new List<Transform[]>();

        // 2. Construir Planta Baja + 4 pisos superiores de la FICCT (p = 0..4, X: -12 a +22)
        for (int p = 0; p < 5; p++)
        {
            float y = p * AlturaPiso;
            GameObject pisoGO = new GameObject($"Piso_{p + 1}");
            pisoGO.transform.SetParent(rootNavegable.transform);

            // Losas del piso SIN tapar el hueco de la escalera (X: -3..+6, Z: +4.2..+11.2)
            // 1) Sur + Pasillo completo (X: -12..+22, Z: -9..+4.2)
            CrearCaja(pisoGO.transform, $"Losa_SurPasillo_P{p + 1}", new Vector3(5f, y - 0.15f, -2.4f), new Vector3(34f, 0.3f, 13.2f), matPiso);
            // 2) Norte-Oeste (X: -12..-3, Z: +4.2..+9)
            CrearCaja(pisoGO.transform, $"Losa_NorteOeste_P{p + 1}", new Vector3(-7.5f, y - 0.15f, 6.6f), new Vector3(9f, 0.3f, 4.8f), matPiso);
            // 3) Norte-Este (pasillo largo de aulas / Laboratorio, X: +6..+22, Z: +4.2..+9)
            CrearCaja(pisoGO.transform, $"Losa_NorteEste_P{p + 1}", new Vector3(14f, y - 0.15f, 6.6f), new Vector3(16f, 0.3f, 4.8f), matPiso);

            if (p == 0)
            {
                CrearCaja(pisoGO.transform, "Losa_Base_Escalera", new Vector3(1.5f, y - 0.15f, 7.7f), new Vector3(9f, 0.3f, 7f), matPiso);
            }

            // Cielo raso (sin tapar el hueco de escalera)
            CrearCaja(rootEdificio.transform, $"Techo_SurPasillo_P{p + 1}", new Vector3(5f, y + AlturaPiso - 0.06f, -2.4f), new Vector3(34f, 0.12f, 13.2f), matTecho, false);
            CrearCaja(rootEdificio.transform, $"Techo_NorteOeste_P{p + 1}", new Vector3(-7.5f, y + AlturaPiso - 0.06f, 6.6f), new Vector3(9f, 0.12f, 4.8f), matTecho, false);
            CrearCaja(rootEdificio.transform, $"Techo_NorteEste_P{p + 1}", new Vector3(14f, y + AlturaPiso - 0.06f, 6.6f), new Vector3(16f, 0.12f, 4.8f), matTecho, false);

            // Paredes exteriores Norte (a ambos lados de la caja de escaleras)
            CrearCaja(pisoGO.transform, $"Pared_Norte_Oeste_P{p + 1}", new Vector3(-7.5f, y + AlturaPiso * 0.5f, ZMax), new Vector3(9f, AlturaPiso, 0.3f), matPared);
            CrearCaja(pisoGO.transform, $"Pared_Norte_Este_P{p + 1}", new Vector3(14f, y + AlturaPiso * 0.5f, ZMax), new Vector3(16f, AlturaPiso, 0.3f), matPared);

            // Paredes COMPLETAMENTE CERRADAS de la caja de escaleras (Z = 2.0 hasta Z = 11.2 -> sin huecos!)
            CrearCaja(pisoGO.transform, $"CajaEsc_Oeste_P{p + 1}", new Vector3(XEscMin, y + AlturaPiso * 0.5f, 6.6f), new Vector3(0.3f, AlturaPiso, 9.2f), matPared);
            CrearCaja(pisoGO.transform, $"CajaEsc_Este_P{p + 1}", new Vector3(XEscMax, y + AlturaPiso * 0.5f, 6.6f), new Vector3(0.3f, AlturaPiso, 9.2f), matPared);
            // Ventanal Norte de la caja de escaleras
            CrearCaja(pisoGO.transform, $"CajaEsc_Norte_Inf_P{p + 1}", new Vector3(XEscMid, y + 0.6f, ZEscMax), new Vector3(9f, 1.2f, 0.3f), matPared);
            CrearCaja(pisoGO.transform, $"CajaEsc_Norte_Vidrio_P{p + 1}", new Vector3(XEscMid, y + 2.35f, ZEscMax), new Vector3(8.6f, 2.3f, 0.12f), matVidrio);

            // Pared Este final del edificio (X = +22)
            if (p == 0)
            {
                CrearCaja(pisoGO.transform, "Pared_Fondo_Este_PB", new Vector3(XMax, y + AlturaPiso * 0.5f, 2.5f), new Vector3(0.3f, AlturaPiso, 13f), matPared);
                CrearCaja(rootEdificio.transform, "Ventanilla_Fondo_PB", new Vector3(XMax - 0.16f, y + 1.55f, 0f), new Vector3(0.08f, 1.1f, 3.0f), matVidrio, false);
            }
            else
            {
                CrearCaja(pisoGO.transform, $"Pared_Este_Sur_P{p + 1}", new Vector3(XMax, y + AlturaPiso * 0.5f, -5.5f), new Vector3(0.3f, AlturaPiso, 7f), matPared);
                CrearCaja(pisoGO.transform, $"Pared_Este_Norte_P{p + 1}", new Vector3(XMax, y + AlturaPiso * 0.5f, 5.5f), new Vector3(0.3f, AlturaPiso, 7f), matPared);
                CrearCaja(pisoGO.transform, $"Antepecho_Este_P{p + 1}", new Vector3(XMax, y + 0.6f, 0f), new Vector3(0.3f, 1.2f, 4f), matPared);
                CrearCaja(pisoGO.transform, $"Ventanal_Este_P{p + 1}", new Vector3(XMax, y + 2.35f, 0f), new Vector3(0.15f, 2.3f, 4f), matVidrio);
            }

            if (p == 0)
            {
                // PLANTA BAJA ABIERTA ESTILO FICCT
                // Galería Sur abierta con columnas blancas
                for (float xc = -11.5f; xc <= 21.5f; xc += 5.5f)
                {
                    CrearCaja(pisoGO.transform, $"Columna_Sur_PB_{xc:0}", new Vector3(xc, y + AlturaPiso * 0.5f, ZMin + 0.35f), new Vector3(0.65f, AlturaPiso, 0.65f), matPared);
                }
                // Columnas interiores de la galería
                CrearCaja(pisoGO.transform, "Columna_Int_PB_1", new Vector3(-5f, y + AlturaPiso * 0.5f, -2.5f), new Vector3(0.65f, AlturaPiso, 0.65f), matPared);
                CrearCaja(pisoGO.transform, "Columna_Int_PB_2", new Vector3(8f, y + AlturaPiso * 0.5f, -2.5f), new Vector3(0.65f, AlturaPiso, 0.65f), matPared);
                CrearCaja(pisoGO.transform, "Columna_Int_PB_3", new Vector3(15f, y + AlturaPiso * 0.5f, -2.5f), new Vector3(0.65f, AlturaPiso, 0.65f), matPared);

                // Bloque del Ascensor en Planta Baja (frente a la escalera: X = +3.7, Z = -3.2)
                ConstruirAscensor(pisoGO.transform, rootEdificio.transform, p, y, new Vector3(3.7f, y, -3.2f), matPared, matAscensor, matMarco);

                // Bancas HORIZONTALES a la derecha (orientadas a lo largo de Z)
                CrearBancaHorizontal(rootEdificio.transform, "Banca_Der_1", new Vector3(-8.5f, y, -5.5f), 3.0f, matMaderaBanca, matMarco);
                CrearBancaHorizontal(rootEdificio.transform, "Banca_Der_2", new Vector3(-3.0f, y, -5.5f), 3.0f, matMaderaBanca, matMarco);
                CrearBancaHorizontal(rootEdificio.transform, "Banca_Der_3", new Vector3(7.5f, y, -6.2f), 3.0f, matMaderaBanca, matMarco);

                // Acceso principal Oeste: 2 columnas gris oscuro + rampa verde
                CrearCaja(pisoGO.transform, "Columna_Gris_Norte", new Vector3(XMin, y + AlturaPiso * 0.5f, 2.3f), new Vector3(0.9f, AlturaPiso, 0.9f), matColumnaGris);
                CrearCaja(pisoGO.transform, "Columna_Gris_Sur", new Vector3(XMin, y + AlturaPiso * 0.5f, -2.3f), new Vector3(0.9f, AlturaPiso, 0.9f), matColumnaGris);
                CrearCaja(pisoGO.transform, "Rampa_Verde_Acceso", new Vector3(XMin - 1.3f, 0.02f, 0f), new Vector3(2.6f, 0.06f, 3.6f), matRampaVerde);

                // Corte izquierdo abierto con banca horizontal
                CrearCaja(pisoGO.transform, "Columna_Izq_Esq_PB", new Vector3(XMin + 0.35f, y + AlturaPiso * 0.5f, ZMax - 0.35f), new Vector3(0.65f, AlturaPiso, 0.65f), matPared);
                CrearCaja(pisoGO.transform, "Muro_CorteIzq_PB", new Vector3(XMin + 3.2f, y + AlturaPiso * 0.5f, 5.5f), new Vector3(0.3f, AlturaPiso, 7.0f), matPared);
                CrearBancaHorizontal(rootEdificio.transform, "Banca_Izq_Corte", new Vector3(XMin + 2.45f, y, 5.5f), 3.4f, matMaderaBanca, matMarco);

                // Pared Norte del pasillo en PB: puerta a la derecha (X=-4.4) hacia la SALA DOCENTE
                CrearCaja(pisoGO.transform, "Pared_PB_Norte_Oeste_Izq", new Vector3(-7.15f, y + AlturaPiso * 0.5f, 2f), new Vector3(3.3f, AlturaPiso, 0.25f), matPared);
                CrearCaja(pisoGO.transform, "Pared_PB_Norte_Oeste_Dintel", new Vector3(-4.4f, y + 2.95f, 2f), new Vector3(2.2f, 1.1f, 0.25f), matPared);
                CrearCaja(pisoGO.transform, "Pared_PB_Norte_Oeste_Der", new Vector3(-3.15f, y + AlturaPiso * 0.5f, 2f), new Vector3(0.3f, AlturaPiso, 0.25f), matPared);
                CrearPuertaInteractuable(rootEdificio.transform, "Puerta_SalaDocente_PB", new Vector3(-5.5f, y, 2f), matPuertaMadera, true, -90f);
                CrearLetrero3D(rootEdificio.transform, "Letrero_SalaDocente", new Vector3(-4.4f, y + 2.75f, 1.82f), Vector3.zero, "SALA DOCENTE");
                // Mesa de Sala Docente adentro (X=-6.2, Z=6.2)
                CrearCaja(rootEdificio.transform, "Mesa_SalaDocente", new Vector3(-6.2f, y + 0.4f, 6.2f), new Vector3(2.6f, 0.8f, 1.1f), matMesaLab);

                // Ala Este Norte en PB: bloque administrativo cerrado con puertas cerradas
                CrearCaja(pisoGO.transform, "Pared_PB_Norte_Este", new Vector3(14f, y + AlturaPiso * 0.5f, 2f), new Vector3(16f, AlturaPiso, 0.25f), matPared);
                CrearPuertaCerradaVisual(rootEdificio.transform, "Puerta_Admin_PB_1", new Vector3(10f, y, 1.85f), matPuertaMadera, matMarco);
                CrearPuertaCerradaVisual(rootEdificio.transform, "Puerta_Admin_PB_2", new Vector3(16f, y, 1.85f), matPuertaMadera, matMarco);
            }
            else
            {
                // PISOS SUPERIORES (2, 3 y 4)
                // Paredes exteriores Oeste y Sur
                CrearCaja(pisoGO.transform, $"Pared_Sur_P{p + 1}", new Vector3(5f, y + AlturaPiso * 0.5f, ZMin), new Vector3(34f, AlturaPiso, 0.3f), matPared);
                CrearCaja(pisoGO.transform, $"Pared_Oeste_P{p + 1}", new Vector3(XMin, y + AlturaPiso * 0.5f, 0f), new Vector3(0.3f, AlturaPiso, 18f), matPared);

                // --- ALA DERECHA AL SALIR DE LA ESCALERA (Oeste, X: -12 a -3): OFICINAS DE AUTORIDADES (Decano en Piso 2) ---
                if (p == 1)
                {
                    // Puerta abierta/interactuable hacia la Oficina del Decano (X = -5.5, Z = 2.0)
                    CrearCaja(pisoGO.transform, "Pared_Decano_Izq", new Vector3(-9.3f, y + AlturaPiso * 0.5f, 2f), new Vector3(5.4f, AlturaPiso, 0.25f), matPared);
                    CrearCaja(pisoGO.transform, "Pared_Decano_Dintel", new Vector3(-5.5f, y + 2.95f, 2f), new Vector3(2.2f, 1.1f, 0.25f), matPared);
                    CrearCaja(pisoGO.transform, "Pared_Decano_Der", new Vector3(-3.7f, y + AlturaPiso * 0.5f, 2f), new Vector3(1.4f, AlturaPiso, 0.25f), matPared);
                    CrearPuertaInteractuable(rootEdificio.transform, "Puerta_Decano_P2", new Vector3(-6.6f, y, 2f), matPuertaMadera, true, -90f);
                    CrearLetrero3D(rootEdificio.transform, "Letrero_Decano", new Vector3(-5.5f, y + 2.75f, 1.82f), Vector3.zero, "DECANATO");
                    // Escritorio del Decano adentro
                    CrearCaja(rootEdificio.transform, "Escritorio_Decano", new Vector3(-8.5f, y + 0.4f, 6.5f), new Vector3(2.2f, 0.8f, 1.0f), matMaderaBanca);
                }
                else
                {
                    CrearCaja(pisoGO.transform, $"Pared_Oficinas_Norte_P{p + 1}", new Vector3(-7.5f, y + AlturaPiso * 0.5f, 2f), new Vector3(9f, AlturaPiso, 0.25f), matPared);
                    CrearPuertaCerradaVisual(rootEdificio.transform, $"Puerta_Oficina_N_P{p + 1}", new Vector3(-7.5f, y, 1.85f), matPuertaMadera, matMarco);
                }
                CrearCaja(pisoGO.transform, $"Pared_Oficinas_Sur_P{p + 1}", new Vector3(-7.5f, y + AlturaPiso * 0.5f, -2f), new Vector3(9f, AlturaPiso, 0.25f), matPared);
                CrearPuertaCerradaVisual(rootEdificio.transform, $"Puerta_Oficina_S_P{p + 1}", new Vector3(-7.5f, y, -1.85f), matPuertaMadera, matMarco);
                // Ventanales de oficina al fondo Oeste
                CrearCaja(rootEdificio.transform, $"Vidrio_Oficina_Fondo_P{p + 1}", new Vector3(XMin + 0.16f, y + 1.8f, 0f), new Vector3(0.08f, 1.8f, 3.4f), matVidrio, false);

                // --- DE FRENTE AL SALIR DE LA ESCALERA (X: -3 a +6, Z = -2): ASCENSOR (no funciona) ---
                CrearCaja(pisoGO.transform, $"Pared_NucleoSur_P{p + 1}", new Vector3(1.5f, y + AlturaPiso * 0.5f, -2f), new Vector3(9f, AlturaPiso, 0.25f), matPared);
                ConstruirAscensor(pisoGO.transform, rootEdificio.transform, p, y, new Vector3(3.7f, y, -1.86f), matPared, matAscensor, matMarco);

                // --- ALA IZQUIERDA AL SALIR DE LA ESCALERA (Este, X: +6 a +22): PASILLO LARGO DE AULAS + LABORATORIO EN 4TO PISO ---
                // En 4to Piso (p == 4) Norte es un solo gran Laboratorio de 16m x 7m (sin muro divisor intermedio)
                if (p != 4)
                {
                    CrearCaja(pisoGO.transform, $"Div_Aulas_Norte_P{p + 1}", new Vector3(14f, y + AlturaPiso * 0.5f, 5.5f), new Vector3(0.25f, AlturaPiso, 7f), matPared);
                }
                CrearCaja(pisoGO.transform, $"Div_Aulas_Sur_P{p + 1}", new Vector3(14f, y + AlturaPiso * 0.5f, -5.5f), new Vector3(0.25f, AlturaPiso, 7f), matPared);

                // Pared Norte del pasillo largo (X: +6..+22, Z = +2):
                // Aula/Lab 1 abierta con PuertaSimple (X=+10) y Aula 2 cerrada (X=+18)
                ConstruirParedAlaAulas(pisoGO.transform, rootEdificio.transform, $"Aulas_Norte_P{p + 1}", y, 2f, true, true, matPared, matVidrio, matMarco, matPuertaMadera);

                // Pared Sur del pasillo largo (X: +6..+22, Z = -2):
                // Aula Sur-1 abierta con PuertaSimple (X=+10), Aula Sur-2 cerrada visualmente (X=+18)
                ConstruirParedAlaAulas(pisoGO.transform, rootEdificio.transform, $"Aulas_Sur_P{p + 1}", y, -2f, false, true, matPared, matVidrio, matMarco, matPuertaMadera);

                // Gran Laboratorio de Computación en 4to Piso (p == 4, X: +6..+22, Z: +2..+9)
                if (p == 4)
                {
                    ConstruirLaboratorioFICCT(rootEdificio.transform, y, matMesaLab, matBordeAzul, matMonitor, matPizarra, matCortinaAzul);
                }
                else
                {
                    CrearCaja(rootEdificio.transform, $"Pizarra_N1_P{p + 1}", new Vector3(6.2f, y + 1.6f, 5.5f), new Vector3(0.08f, 1.2f, 3.6f), matPizarra, false);
                }
                CrearCaja(rootEdificio.transform, $"Pizarra_S1_P{p + 1}", new Vector3(6.2f, y + 1.6f, -5.5f), new Vector3(0.08f, 1.2f, 3.6f), matPizarra, false);
            }

            // Escalera en U en el núcleo Norte (conecta PB -> P1 -> P2 -> P3 -> P4)
            if (p < 4)
            {
                ConstruirEscaleraEnUNorte(pisoGO.transform, rootEdificio.transform, p, y, matPiso, matEscalon, matPared, matPasamanos);
            }

            // Tubos LED decorativos en el techo + luces optimizadas (1 normal y 1 de emergencia por piso para altos FPS)
            for (float xLed = -9f; xLed <= 20f; xLed += 6.5f)
            {
                CrearCaja(rootEdificio.transform, $"TuboLED_P{p + 1}_{xLed:0}", new Vector3(xLed, y + AlturaPiso - 0.14f, 0f), new Vector3(1.4f, 0.06f, 0.18f), matLed, false);
            }
            Light lNormal = CrearLuz($"LuzNormal_P{p + 1}", rootEdificio.transform, new Vector3(5f, y + 3.0f, 0f), new Color(0.96f, 0.98f, 1f), 2.2f, 26f, true);
            lucesNormales.Add(lNormal);

            Light lEmerg = CrearLuz($"LuzEmergencia_P{p + 1}", rootEdificio.transform, new Vector3(5f, y + 3.0f, 0f), new Color(1f, 0.12f, 0.08f), 0f, 24f, false);
            lucesEmergencia.Add(lEmerg);

            // Waypoints de actividad previa
            Transform wpRoot = new GameObject($"Waypoints_P{p + 1}").transform;
            wpRoot.SetParent(rootEdificio.transform);
            Transform[] wps = (p == 0)
                ? new Transform[]
                {
                    CrearPunto(wpRoot, "WP_PB_Oeste", new Vector3(-8f, y, 0f)),
                    CrearPunto(wpRoot, "WP_PB_Centro", new Vector3(2f, y, 0f)),
                    CrearPunto(wpRoot, "WP_PB_Este", new Vector3(14f, y, 0f)),
                    CrearPunto(wpRoot, "WP_PB_Galeria1", new Vector3(-6f, y, -3.5f)),
                    CrearPunto(wpRoot, "WP_PB_Galeria2", new Vector3(10f, y, -4.5f)),
                }
                : new Transform[]
                {
                    CrearPunto(wpRoot, $"WP_HallEsc_P{p + 1}", new Vector3(2f, y, 0f)),
                    CrearPunto(wpRoot, $"WP_PasilloAulas1_P{p + 1}", new Vector3(10f, y, 0f)),
                    CrearPunto(wpRoot, $"WP_PasilloAulas2_P{p + 1}", new Vector3(18f, y, 0f)),
                    CrearPunto(wpRoot, $"WP_AulaN1_P{p + 1}", new Vector3(10f, y, 5.2f)),
                    CrearPunto(wpRoot, $"WP_AulaS1_P{p + 1}", new Vector3(10f, y, -5.2f)),
                };
            waypointsPorPiso.Add(wps);
        }

        // Techo final de la caja de escaleras (encima del 4to piso)
        CrearCaja(rootEdificio.transform, "Techo_CajaEscaleras", new Vector3(XEscMid, 5 * AlturaPiso, 6.6f), new Vector3(9.4f, 0.3f, 9.6f), matPared);

        // 3. Bake automático del NavMesh y guardado persistente como Asset (para que funcione en el ejecutable!)
        NavMeshSurface superficie = rootNavegable.AddComponent<NavMeshSurface>();
        superficie.collectObjects = CollectObjects.Children;
        superficie.BuildNavMesh();
        if (superficie.navMeshData != null)
        {
            string rutaNav = "Assets/Scenes/FICCT_NavMesh.asset";
            if (AssetDatabase.LoadAssetAtPath<NavMeshData>(rutaNav) != null)
            {
                AssetDatabase.DeleteAsset(rutaNav);
            }
            AssetDatabase.CreateAsset(superficie.navMeshData, rutaNav);
            EditorUtility.SetDirty(superficie);
        }
        rootNavegable.AddComponent<VerificadorNavMesh>();

        // 4. Jugador (inicia en el acceso principal de Planta Baja mirando hacia adentro)
        GameObject jugador = CrearJugador(new Vector3(-10f, 0.1f, 0f), new Vector3(0f, 90f, 0f), out ControladorPrimeraPersona ctrlJugador, out SaludJugador saludJugador, out InteractorJugador interactorJugador);
        LimiteEscenario limite = jugador.AddComponent<LimiteEscenario>();
        limite.Configurar(ctrlJugador, new Bounds(new Vector3(-4f, 9f, -3f), new Vector3(74f, 34f, 52f)));

        // 5. Señales de salida con Shader Graph
        SenalSalida senalPrincipal = CrearSenalSalida(rootEdificio.transform, "Senal_SalidaPrincipal", new Vector3(-11.75f, 2.85f, 0f), new Vector3(0f, 90f, 0f), matSenal);
        SenalSalida senalEmergencia = CrearSenalSalida(rootEdificio.transform, "Senal_SalidaEmergencia", new Vector3(2f, 2.85f, -8.5f), Vector3.zero, matSenal);
        SenalSalida senalEscP2 = CrearSenalSalida(rootEdificio.transform, "Senal_Escalera_P2", new Vector3(1.5f, AlturaPiso + 2.85f, 2.1f), Vector3.zero, matSenal);
        SenalSalida senalEscP3 = CrearSenalSalida(rootEdificio.transform, "Senal_Escalera_P3", new Vector3(1.5f, 2 * AlturaPiso + 2.85f, 2.1f), Vector3.zero, matSenal);

        // 6. Fuego, propagación y humo (CON materiales URP para evitar manchas rosas!)
        GameObject prefabFuego = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Fuego.prefab");
        List<Fuego> focosIniciales = new List<Fuego>();
        List<Fuego> focosPropagacion = new List<Fuego>();
        List<ZonaHumo> zonasHumo = new List<ZonaHumo>();

        focosIniciales.Add(CrearFuego(prefabFuego, rootEdificio.transform, "Fuego_Pequeno_PB", new Vector3(7f, 0f, 0.5f), true));
        focosIniciales.Add(CrearFuego(prefabFuego, rootEdificio.transform, "Fuego_Pequeno_Lab_P2", new Vector3(10f, AlturaPiso, 4.5f), true));
        focosIniciales.Add(CrearFuego(prefabFuego, rootEdificio.transform, "Fuego_Grande_P3", new Vector3(16f, 2 * AlturaPiso, -4.5f), false));

        focosPropagacion.Add(CrearFuego(prefabFuego, rootEdificio.transform, "Fuego_Prop_P2_Pasillo", new Vector3(15f, AlturaPiso, 0f), true));
        focosPropagacion.Add(CrearFuego(prefabFuego, rootEdificio.transform, "Fuego_Prop_P3_Pasillo", new Vector3(8f, 2 * AlturaPiso, 0f), false));
        focosPropagacion.Add(CrearFuego(prefabFuego, rootEdificio.transform, "Fuego_Prop_P4_Pasillo", new Vector3(14f, 3 * AlturaPiso, 0f), false));

        zonasHumo.Add(CrearZonaHumo(rootEdificio.transform, "ZonaHumo_Lab_P2", new Vector3(10f, AlturaPiso + 1.2f, 5.0f), new Vector3(7.5f, 2.5f, 5.5f), matHumoParticula));
        zonasHumo.Add(CrearZonaHumo(rootEdificio.transform, "ZonaHumo_Pasillo_P3", new Vector3(12f, 2 * AlturaPiso + 1.2f, 0f), new Vector3(10f, 2.5f, 3.6f), matHumoParticula));

        // 7. Ruta bloqueada (Salida Principal en la rampa verde bloqueada tras 20s)
        RutaBloqueada rutaBloqueada = CrearRutaBloqueada(rootEdificio.transform, new Vector3(-12.2f, 0f, 0f), new Vector3(1.8f, 3f, 4.0f), prefabFuego, senalPrincipal, matColumnaGris);

        // 8. Extintores con partículas URP blancas (sin manchas rosas!)
        CrearExtintor(rootEdificio.transform, "Extintor_PB", new Vector3(-6.4f, 0.9f, 1.65f), matEspumaParticula);
        CrearExtintor(rootEdificio.transform, "Extintor_P2", new Vector3(7.2f, AlturaPiso + 0.9f, 1.65f), matEspumaParticula);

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

        // 10. Misión extra: Pulsador de Alarma (PB, pared izquierda junto al extintor)
        CrearPulsadorAlarma(rootEdificio.transform, new Vector3(-7.6f, 1.35f, 1.82f), gestorEmergencia);

        // 11. 24 Personas normales + 3 Personas atrapadas
        GameObject prefabPersona = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Persona.prefab");
        List<PersonaEvacuando> personasNormales = new List<PersonaEvacuando>();
        Transform rootPersonas = new GameObject("Personas_FICCT").transform;

        int contador = 0;
        for (int p = 0; p < 5; p++)
        {
            Transform[] wps = waypointsPorPiso[p];
            for (int i = 0; i < 5; i++)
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
                if (esDesorientada)
                {
                    AgregarEtiqueta3D(pe.transform, "Desorientado [E]", new Color(1f, 0.9f, 0.25f));
                }
                personasNormales.Add(pe);
            }
        }

        // Personajes especiales solicitados:
        // - Docente 1 (Sala Docente PB): evacúa solo al sonar la alarma
        // - Docente 2 (Sala Docente PB): atrapado para rescatar (E)
        // - Decano (Oficina Decanato Piso 2): atrapado para rescatar (E)
        // - Auxiliar de Lab (Laboratorio Piso 4): atrapado para rescatar (E)
        Transform[] wpSalaDocente = new Transform[]
        {
            CrearPunto(rootPersonas, "WP_SalaDocente_1", new Vector3(-7.4f, 0f, 4.2f)),
            CrearPunto(rootPersonas, "WP_SalaDocente_2", new Vector3(-4.8f, 0f, 4.2f))
        };

        PersonaEvacuando docente1 = CrearPersonaConRol(prefabPersona, rootPersonas, "Docente_1_SalaDocente", new Vector3(-7.4f, 0f, 4.2f), puntoEncuentroGO.transform, wpSalaDocente, matDocente, "Docente");
        PersonaEvacuando docenteP2 = CrearPersonaConRol(prefabPersona, rootPersonas, "Docente_Piso2", new Vector3(10.0f, AlturaPiso, 5.2f), puntoEncuentroGO.transform, waypointsPorPiso[1], matDocente, "Docente");
        PersonaEvacuando docenteP3 = CrearPersonaConRol(prefabPersona, rootPersonas, "Docente_Piso3", new Vector3(10.0f, 2 * AlturaPiso, -5.2f), puntoEncuentroGO.transform, waypointsPorPiso[2], matDocente, "Docente");
        PersonaEvacuando docenteP4 = CrearPersonaConRol(prefabPersona, rootPersonas, "Docente_Piso4", new Vector3(10.0f, 3 * AlturaPiso, 5.2f), puntoEncuentroGO.transform, waypointsPorPiso[3], matDocente, "Docente");
        personasNormales.Add(docente1);
        personasNormales.Add(docenteP2);
        personasNormales.Add(docenteP3);
        personasNormales.Add(docenteP4);

        CrearAtrapadaConRol(prefabPersona, rootPersonas, "Docente_2_Atrapado_SalaDocente", new Vector3(-4.8f, 0f, 4.5f), puntoEncuentroGO.transform, matDocente, "Docente");
        CrearAtrapadaConRol(prefabPersona, rootPersonas, "Decano_Atrapado_P2", new Vector3(-6.8f, AlturaPiso, 5.2f), puntoEncuentroGO.transform, matDecano, "Decano");
        CrearAtrapadaConRol(prefabPersona, rootPersonas, "AuxiliarLab_Atrapado_P4", new Vector3(14.5f, 4 * AlturaPiso, 5.5f), puntoEncuentroGO.transform, matAuxiliar, "Auxiliar de Lab");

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
        Debug.Log("¡Escenario FICCT pulido (sin manchas rosas, ascensor, oficinas a la derecha, aulas a la izquierda y puertas) guardado!");
    }

    static void ConstruirAscensor(Transform padreCol, Transform padreDeco, int p, float y, Vector3 posFrente, Material matPared, Material matMetal, Material matMarco)
    {
        // Marco exterior del ascensor + 2 hojas metálicas cerradas + panel de llamada (no funcional)
        CrearCaja(padreDeco, $"Ascensor_Marco_P{p + 1}", posFrente + new Vector3(0f, 1.3f, 0f), new Vector3(2.2f, 2.6f, 0.14f), matMarco, false);
        CrearCaja(padreDeco, $"Ascensor_PuertaIzq_P{p + 1}", posFrente + new Vector3(-0.46f, 1.2f, 0.04f), new Vector3(0.88f, 2.35f, 0.10f), matMetal, false);
        CrearCaja(padreDeco, $"Ascensor_PuertaDer_P{p + 1}", posFrente + new Vector3(0.46f, 1.2f, 0.04f), new Vector3(0.88f, 2.35f, 0.10f), matMetal, false);
        CrearCaja(padreDeco, $"Ascensor_Botonera_P{p + 1}", posFrente + new Vector3(1.28f, 1.2f, 0.05f), new Vector3(0.16f, 0.35f, 0.06f), matMarco, false);

        // En Planta Baja el ascensor necesita su cubo estructural detrás porque la galería es abierta
        if (p == 0)
        {
            CrearCaja(padreCol, "Cubo_Ascensor_PB", posFrente + new Vector3(0f, AlturaPiso * 0.5f, -1.2f), new Vector3(2.6f, AlturaPiso, 2.4f), matPared);
        }
    }

    static void ConstruirParedAlaAulas(
        Transform padreCol, Transform padreDeco, string nombre, float y, float z,
        bool ladoNorte, bool agregarPuertaInteractuableEnPrimera,
        Material matPared, Material matVidrio, Material matMarco, Material matPuertaMadera)
    {
        // Cubre X: +6 a +22 (16m):
        // Aula 1 (X: +6..+14): puerta en X = +10 (hueco +8.9 a +11.1, ancho 2.2m)
        // Aula 2 (X: +14..+22): pared cerrada con puerta cerrada visual en X = +18 (no hace falta abrir todas las aulas)
        CrearCaja(padreCol, $"{nombre}_TramoA", new Vector3(7.45f, y + AlturaPiso * 0.5f, z), new Vector3(2.9f, AlturaPiso, 0.25f), matPared);
        CrearCaja(padreCol, $"{nombre}_Dintel1", new Vector3(10f, y + 2.95f, z), new Vector3(2.2f, 1.1f, 0.25f), matPared);
        CrearCaja(padreCol, $"{nombre}_TramoB", new Vector3(16.55f, y + AlturaPiso * 0.5f, z), new Vector3(10.9f, AlturaPiso, 0.25f), matPared);

        // Puerta cerrada visual en Aula 2 (X = +18)
        float zPuertaCerrada = ladoNorte ? z - 0.14f : z + 0.14f;
        CrearPuertaCerradaVisual(padreDeco, $"{nombre}_PuertaCerrada2", new Vector3(18f, y, zPuertaCerrada), matPuertaMadera, matMarco);

        // Puerta interactuable (abierta al inicio para que entren NPCs, con tecla E se abre/cierra) en Aula 1
        if (agregarPuertaInteractuableEnPrimera)
        {
            CrearPuertaInteractuable(padreDeco, $"{nombre}_PuertaAula1", new Vector3(8.9f, y, z), matPuertaMadera, true, ladoNorte ? -90f : 90f);
        }

        // Ventanas altas hacia el pasillo
        foreach (float xv in new[] { 7.4f, 13.5f, 19.5f })
        {
            CrearCaja(padreDeco, $"{nombre}_Ventana_{xv:0}", new Vector3(xv, y + 2.45f, z), new Vector3(2.4f, 0.72f, 0.28f), matMarco, false);
            CrearCaja(padreDeco, $"{nombre}_Vidrio_{xv:0}", new Vector3(xv, y + 2.45f, z), new Vector3(2.2f, 0.56f, 0.30f), matVidrio, false);
        }
    }

    static void CrearPuertaCerradaVisual(Transform padre, string nombre, Vector3 pos, Material matPuerta, Material matMarco)
    {
        CrearCaja(padre, $"{nombre}_Marco", pos + new Vector3(0f, 1.25f, 0f), new Vector3(1.25f, 2.5f, 0.08f), matMarco, false);
        CrearCaja(padre, $"{nombre}_Hoja", pos + new Vector3(0f, 1.2f, 0f), new Vector3(1.1f, 2.4f, 0.11f), matPuerta, false);
    }

    static void CrearPuertaInteractuable(Transform padre, string nombre, Vector3 posBisagra, Material matPuerta, bool iniciarAbierta, float anguloAbierta)
    {
        GameObject pivote = new GameObject(nombre);
        pivote.transform.SetParent(padre);
        pivote.transform.position = posBisagra;
        GameObject hoja = CrearCaja(pivote.transform, "Hoja", posBisagra + new Vector3(1.05f, 1.2f, 0f), new Vector3(2.1f, 2.4f, 0.08f), matPuerta);
        hoja.transform.localPosition = new Vector3(1.05f, 1.2f, 0f);
        PuertaSimple ps = pivote.AddComponent<PuertaSimple>();
        ps.Configurar(pivote.transform, iniciarAbierta, anguloAbierta);
    }

    static void CrearLetrero3D(Transform padre, string nombre, Vector3 pos, Vector3 rot, string texto)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre);
        go.transform.position = pos;
        go.transform.eulerAngles = rot;
        TextMeshPro tmp = go.AddComponent<TextMeshPro>();
        tmp.text = texto;
        tmp.fontSize = 3.2f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(0.12f, 0.16f, 0.25f);
        RectTransform rt = go.GetComponent<RectTransform>();
        if (rt != null) rt.sizeDelta = new Vector2(4f, 0.8f);
    }

    static PersonaEvacuando CrearPersonaConRol(
        GameObject prefab, Transform padre, string nombre, Vector3 pos,
        Transform encuentro, Transform[] wps, Material matRol, string etiqueta)
    {
        PersonaEvacuando pe = CrearPersonaNormal(prefab, padre, nombre, pos, encuentro, null, wps, false, 1.2f, 3.6f, matRol);
        AgregarEtiqueta3D(pe.transform, etiqueta, Color.white);
        return pe;
    }

    static void AgregarEtiqueta3D(Transform padre, string texto, Color color)
    {
        GameObject lbl = new GameObject("Etiqueta_" + texto);
        lbl.transform.SetParent(padre);
        lbl.transform.localPosition = new Vector3(0f, 2.25f, 0f);
        TextMeshPro tmp = lbl.AddComponent<TextMeshPro>();
        tmp.text = texto;
        tmp.fontSize = 2.6f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = color;
        RectTransform rt = lbl.GetComponent<RectTransform>();
        if (rt != null) rt.sizeDelta = new Vector2(4.0f, 0.8f);
    }

    static void CrearBancaHorizontal(Transform padre, string nombre, Vector3 pos, float largoZ, Material matMadera, Material matMetal)
    {
        GameObject banca = new GameObject(nombre);
        banca.transform.SetParent(padre);
        banca.transform.position = pos;
        CrearCaja(banca.transform, "Asiento", pos + new Vector3(0f, 0.45f, 0f), new Vector3(0.65f, 0.08f, largoZ), matMadera);
        float offsetPata = largoZ * 0.4f;
        CrearCaja(banca.transform, "Pata_Norte", pos + new Vector3(0f, 0.22f, offsetPata), new Vector3(0.55f, 0.44f, 0.08f), matMetal, false);
        CrearCaja(banca.transform, "Pata_Sur", pos + new Vector3(0f, 0.22f, -offsetPata), new Vector3(0.55f, 0.44f, 0.08f), matMetal, false);
    }

    static void ConstruirEscaleraEnUNorte(Transform padreNav, Transform padreDeco, int p, float y, Material matPiso, Material matEscalon, Material matPared, Material matPasamanos)
    {
        float yMedio = y + AlturaPiso * 0.5f;
        float yArriba = y + AlturaPiso;

        // Descanso intermedio (Norte: X -2.9..+5.9, Z +8.7..+11.1)
        CrearCaja(padreNav, $"Descanso_Intermedio_P{p + 1}", new Vector3(XEscMid, yMedio - 0.15f, 9.9f), new Vector3(8.8f, 0.3f, 2.4f), matPiso);

        // Muro central divisor (X = +1.5, Z: +4.2..+8.7)
        CrearCaja(padreNav, $"Muro_Central_Esc_P{p + 1}", new Vector3(XEscMid, y + AlturaPiso * 0.5f, 6.45f), new Vector3(0.25f, AlturaPiso, 4.5f), matPared);

        // Tramo 1 (Oeste, X = -0.7, ancho 4.0): sube de Z = 4.2 (y) a Z = 8.7 (yMedio)
        ConstruirTramoEscaleraZ(padreNav, padreDeco, $"Tramo1_P{p + 1}", new Vector3(-0.7f, y, ZEscInicio), new Vector3(-0.7f, yMedio, ZEscFin), 4.0f, -2.75f, matEscalon, matPasamanos);

        // Tramo 2 (Este, X = +3.7, ancho 4.0): sube de Z = 8.7 (yMedio) de vuelta a Z = 4.2 (yArriba)
        ConstruirTramoEscaleraZ(padreNav, padreDeco, $"Tramo2_P{p + 1}", new Vector3(3.7f, yMedio, ZEscFin), new Vector3(3.7f, yArriba, ZEscInicio), 4.0f, 5.75f, matEscalon, matPasamanos);
    }

    static void ConstruirTramoEscaleraZ(Transform padreNav, Transform padreDeco, string nombre, Vector3 inicio, Vector3 fin, float ancho, float xPasamanos, Material matEscalon, Material matPasamanos)
    {
        Vector3 centro = (inicio + fin) * 0.5f;
        float largo = Vector3.Distance(inicio, fin);
        // Losa inclinada sólida y visible debajo de los peldaños (sirve para NavMesh, colisión suave y base visual sin huecos)
        GameObject rampa = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rampa.name = $"{nombre}_RampaNav";
        rampa.transform.SetParent(padreNav);
        rampa.transform.position = centro - new Vector3(0f, 0.16f, 0f);
        rampa.transform.LookAt(fin - new Vector3(0f, 0.16f, 0f));
        rampa.transform.localScale = new Vector3(ancho, 0.28f, largo + 0.25f);
        rampa.GetComponent<Renderer>().sharedMaterial = matEscalon;

        // 10 peldaños sólidos encima de la losa inclinada
        int peldanos = 10;
        float pasoY = (fin.y - inicio.y) / peldanos;
        float pasoZ = (fin.z - inicio.z) / peldanos;
        for (int i = 0; i < peldanos; i++)
        {
            float pz = inicio.z + pasoZ * (i + 0.5f);
            float py = inicio.y + pasoY * (i + 0.5f);
            CrearCaja(padreDeco, $"{nombre}_Peldano_{i}", new Vector3(inicio.x, py - 0.06f, pz), new Vector3(ancho, pasoY + 0.14f, Mathf.Abs(pasoZ) + 0.06f), matEscalon, false);
        }

        GameObject pasamanos = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pasamanos.name = $"{nombre}_Pasamanos";
        pasamanos.transform.SetParent(padreDeco);
        pasamanos.transform.position = new Vector3(xPasamanos, centro.y + 0.95f, centro.z);
        pasamanos.transform.LookAt(new Vector3(xPasamanos, fin.y + 0.95f, fin.z));
        pasamanos.transform.localScale = new Vector3(0.08f, 0.08f, largo);
        pasamanos.GetComponent<Renderer>().sharedMaterial = matPasamanos;
        Object.DestroyImmediate(pasamanos.GetComponent<Collider>());
    }

    static void ConstruirLaboratorioFICCT(Transform padre, float y, Material matMesa, Material matBorde, Material matMonitor, Material matPizarra, Material matCortina)
    {
        // Gran Laboratorio de Computación en Piso 4 (X: +6..+22, Z: +2..+9):
        // Pizarrón blanco al fondo (Este, X = 21.8), cortina azul en la pared exterior Norte,
        // y 4 filas de mesas orientadas hacia el pizarrón (perpendiculares al pasillo, con corredor central en Z = 5.5).
        CrearCaja(padre, "Lab_Pizarra", new Vector3(21.8f, y + 1.65f, 5.5f), new Vector3(0.08f, 1.25f, 3.8f), matPizarra, false);
        CrearCaja(padre, "Lab_CortinaAzul", new Vector3(14f, y + 1.85f, 8.8f), new Vector3(15.2f, 2.8f, 0.12f), matCortina, false);

        float[] xsFila = new[] { 8.5f, 11.8f, 15.1f, 18.4f };
        float[] zsColumna = new[] { 3.7f, 7.3f };

        foreach (float xf in xsFila)
        {
            foreach (float zc in zsColumna)
            {
                // Mesa orientada a lo largo de Z (mirando hacia el pizarrón en +X, NO hacia la puerta!)
                CrearCaja(padre, $"Lab_Mesa_{xf:0}_{zc:0}", new Vector3(xf, y + 0.74f, zc), new Vector3(0.85f, 0.08f, 2.5f), matMesa);
                CrearCaja(padre, $"Lab_Borde_{xf:0}_{zc:0}", new Vector3(xf, y + 0.70f, zc), new Vector3(0.89f, 0.05f, 2.54f), matBorde, false);
                CrearCaja(padre, $"Lab_PataA_{xf:0}_{zc:0}", new Vector3(xf, y + 0.36f, zc - 1.1f), new Vector3(0.75f, 0.72f, 0.08f), matBorde, false);
                CrearCaja(padre, $"Lab_PataB_{xf:0}_{zc:0}", new Vector3(xf, y + 0.36f, zc + 1.1f), new Vector3(0.75f, 0.72f, 0.08f), matBorde, false);

                // 3 monitores blancos mirando hacia el pizarrón (+X)
                for (int m = -1; m <= 1; m++)
                {
                    CrearCaja(padre, $"Lab_Monitor_{xf:0}_{zc:0}_{m}", new Vector3(xf + 0.18f, y + 1.02f, zc + m * 0.78f), new Vector3(0.04f, 0.36f, 0.52f), matMonitor, false);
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

    static Material CargarOCrearMaterialParticula(string ruta, Color color)
    {
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (mat != null) return mat;

        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");
        mat = new Material(shader);
        mat.SetColor("_BaseColor", color);
        mat.color = color;
        // Configurar superficie transparente
        mat.SetFloat("_Surface", 1f);
        mat.renderQueue = 3000;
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
        l.shadows = LightShadows.None;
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

    static ZonaHumo CrearZonaHumo(Transform padre, string nombre, Vector3 pos, Vector3 tamano, Material matParticula)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre);
        go.transform.position = pos;
        BoxCollider col = go.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = tamano;

        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startColor = new Color(0.28f, 0.28f, 0.28f, 0.35f);
        main.startSize = 1.4f;
        main.startLifetime = 3.5f;
        main.maxParticles = 18;
        main.playOnAwake = false;
        var emission = ps.emission;
        emission.rateOverTime = 4f;
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = tamano;

        ParticleSystemRenderer psr = go.GetComponent<ParticleSystemRenderer>();
        if (psr != null && matParticula != null) psr.sharedMaterial = matParticula;

        ZonaHumo zh = go.AddComponent<ZonaHumo>();
        SerializedObject so = new SerializedObject(zh);
        so.FindProperty("particulasHumo").objectReferenceValue = ps;
        so.ApplyModifiedPropertiesWithoutUndo();
        return zh;
    }

    static RutaBloqueada CrearRutaBloqueada(Transform padre, Vector3 pos, Vector3 tamanoObs, GameObject prefabFuego, SenalSalida senal, Material matEscombros)
    {
        GameObject go = new GameObject("RutaBloqueada_SalidaPrincipal");
        go.transform.SetParent(padre);
        go.transform.position = pos;

        NavMeshObstacle obs = go.AddComponent<NavMeshObstacle>();
        obs.shape = NavMeshObstacleShape.Box;
        obs.size = tamanoObs;
        obs.carving = true;
        obs.enabled = false;

        GameObject visual = CrearCaja(go.transform, "Escombros", pos + new Vector3(0f, 1f, 0f), new Vector3(1.2f, 2f, 3.6f), matEscombros);
        visual.SetActive(false);

        Fuego fuego = CrearFuego(prefabFuego, go.transform, "Fuego_Bloqueo", pos, false);

        RutaBloqueada rb = go.AddComponent<RutaBloqueada>();
        rb.Configurar(visual, fuego, senal);
        return rb;
    }

    static void CrearExtintor(Transform padre, string nombre, Vector3 pos, Material matEspuma)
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
        main.startSize = 0.22f;
        main.startLifetime = 0.65f;
        main.playOnAwake = false;
        var emission = ps.emission;
        emission.rateOverTime = 45f;

        ParticleSystemRenderer psr = psGO.GetComponent<ParticleSystemRenderer>();
        if (psr != null && matEspuma != null) psr.sharedMaterial = matEspuma;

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

    static void CrearPuertaCortafuegoEnMarco(Transform padre, Vector3 posBisagra, PropagadorIncendio prop, ZonaHumo[] humos)
    {
        // Pivoteada en el borde izquierdo de la puerta del Laboratorio (X=8.9, Z=2.0)
        // Abierta (90°) queda dentro del laboratorio pegada a la pared; cerrada (0°) sella el vano de 2.2m!
        GameObject pivote = new GameObject("Puerta_Cortafuego_Mision");
        pivote.transform.SetParent(padre);
        pivote.transform.position = posBisagra;

        GameObject hoja = GameObject.CreatePrimitive(PrimitiveType.Cube);
        hoja.name = "Hoja_Puerta";
        hoja.transform.SetParent(pivote.transform);
        hoja.transform.localPosition = new Vector3(1.1f, 1.2f, 0f);
        hoja.transform.localScale = new Vector3(2.2f, 2.4f, 0.12f);
        hoja.GetComponent<Renderer>().sharedMaterial = CargarOCrearMaterial("Assets/Materiales/Mat_PuertaCortafuego.mat", new Color(0.75f, 0.22f, 0.14f));

        PuertaCortafuego pc = pivote.AddComponent<PuertaCortafuego>();
        pc.Configurar(pivote.transform, prop, humos);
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

    static void CrearAtrapadaConRol(
        GameObject prefab, Transform padre, string nombre, Vector3 pos,
        Transform encuentro, Material matRol, string etiqueta)
    {
        GameObject go = prefab != null ? (GameObject)PrefabUtility.InstantiatePrefab(prefab, padre) : GameObject.CreatePrimitive(PrimitiveType.Capsule);
        go.name = nombre;
        go.transform.position = pos;

        PersonaEvacuando antiguo = go.GetComponent<PersonaEvacuando>();
        if (antiguo != null) Object.DestroyImmediate(antiguo);

        foreach (Renderer r in go.GetComponentsInChildren<Renderer>()) r.sharedMaterial = matRol;

        PersonaAtrapada pa = go.AddComponent<PersonaAtrapada>();
        Transform cuerpo = go.transform.childCount > 0 ? go.transform.GetChild(0) : go.transform;
        pa.Configurar(encuentro, cuerpo, etiqueta);

        GameObject lbl = new GameObject("Etiqueta_" + etiqueta);
        lbl.transform.SetParent(pa.transform);
        lbl.transform.localPosition = new Vector3(0f, 2.25f, 0f);
        TextMeshPro tmp = lbl.AddComponent<TextMeshPro>();
        tmp.text = $"{etiqueta}\n[Rescatar E]";
        tmp.fontSize = 2.6f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(1f, 0.85f, 0.25f);
        RectTransform rt = lbl.GetComponent<RectTransform>();
        if (rt != null) rt.sizeDelta = new Vector2(4.0f, 0.9f);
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
        gestor.Configurar(3, 35f, rutaBloqueada, ctrl, txtMisiones, txtAviso, txtTiempo, panelResImg.gameObject, txtTitulo, txtDetalle, btn);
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
