# Simulacro de Incendio en la FICCT (Unity 6)

Proyecto de Segundo Parcial para **Programación Gráfica (UAGRM)** basado en el simulador de evacuación de clase, ampliado a un edificio de 4 pisos ambientado en la FICCT.

---

## Controles

| Acción | Tecla / Botón |
| --- | --- |
| Moverse | `W`, `A`, `S`, `D` |
| Mirar | Mouse |
| Correr | `Shift` izquierdo |
| Agacharse (reduce daño por humo) | `Ctrl` izquierdo o `C` |
| Interactuar (rescatar, guiar, extintor, alarma, puerta) | `E` |
| Usar extintor (cuando está equipado) | Clic izquierdo |
| Reiniciar simulacro (al terminar) | `R` o botón **Reiniciar simulacro** |

---

## Misiones

1. **Evacuar al punto de encuentro (Patio):** llegar a la zona segura exterior antes de ser vencido por el fuego o el humo.
2. **Salvar personas atrapadas (3):** encontrar a las 3 personas heridas/atrapadas (en Piso 2, Piso 3 y Piso 4), interactuar con `E` y guiarlas hasta el patio.
3. **Misión extra:**
   - **Activar pulsador de alarma** (`E`) en el pasillo de Planta Baja.
   - **Guiar personas desorientadas** (`E`) que se quedan quietas al sonar la alarma.

---

## Video de respaldo
- `Demo_Simulacro_FICCT.webm`: grabación de partida completa del simulacro.

---

## Dónde está implementado cada requerimiento

### 1. Ambiente de la FICCT
- **Edificio de 4 pisos, aulas, laboratorio (Piso 4), escaleras en U, patio y 2 salidas (Principal y Emergencia):** `Assets/Editor/ConstruirEscenarioFICCT.cs` y escena generada `Assets/Scenes/FICCT.unity`.
- **Colisiones y límites del escenario:** colliders en losas/paredes/cercos del patio + `Assets/Scripts/LimiteEscenario.cs`.

### 2. Más personas en movimiento (≥ 20 con NavMesh)
- **24 personas normales + 3 atrapadas (27 en total):** `Assets/Editor/ConstruirEscenarioFICCT.cs`.
- **Actividad previa antes de la alarma, evacuación con velocidades/rutas variadas y personas desorientadas:** `Assets/Scripts/Emergencia/PersonaEvacuando.cs`.

### 3. Misiones extra y pantalla de resultados
- **Salvar personas atrapadas (tecla `E` y seguimiento al jugador):** `Assets/Scripts/Emergencia/PersonaAtrapada.cs`.
- **Activar pulsador de alarma:** `Assets/Scripts/Emergencia/PulsadorAlarma.cs`.
- **Puertas de aulas interactuables:** `Assets/Scripts/Emergencia/PuertaSimple.cs`.
- **Interacción con tecla `E`:** `Assets/Scripts/Interaccion/IInteractuable.cs` y `Assets/Scripts/Interaccion/InteractorJugador.cs`.
- **Pantalla de resultados (tiempo, salvados, misiones, éxito/fracaso, reiniciar) y punto de encuentro:** `Assets/Scripts/Emergencia/GestorSimulacro.cs` y `Assets/Scripts/Emergencia/ZonaSegura.cs`.

### 4. Nuevas implementaciones
- **Extintor (raycast + partículas para fuegos pequeños; los grandes no se apagan):** `Assets/Scripts/Emergencia/Extintor.cs` y `Assets/Scripts/Emergencia/Fuego.cs`.
- **Propagación del fuego y humo (corrutinas/temporizadores) y daño más rápido de pie que agachado:** `Assets/Scripts/Emergencia/PropagadorIncendio.cs`, `Assets/Scripts/Emergencia/ZonaHumo.cs`, `Assets/Scripts/Emergencia/HumoAmbiente.cs`, `Assets/Scripts/ControladorPrimeraPersona.cs` y `Assets/Scripts/Emergencia/SaludJugador.cs`.
- **Ruta bloqueada (`NavMeshObstacle` con `carving = true`):** `Assets/Scripts/Emergencia/RutaBloqueada.cs`.
- **Señalización e iluminación de emergencia (corte de luces normales y señales por estado):** `Assets/Scripts/Emergencia/LucesAlarma.cs` y `Assets/Scripts/Emergencia/SenalSalida.cs`.

