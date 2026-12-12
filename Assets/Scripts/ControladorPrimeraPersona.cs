using UnityEngine;
using UnityEngine.InputSystem;

// Mueve al jugador en primera persona con CharacterController e Input Actions.
// Incluye agacharse (Ctrl izquierdo o C) para reducir el daño por humo.
[RequireComponent(typeof(CharacterController))]
public class ControladorPrimeraPersona : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] Transform camara;
    [SerializeField] InputActionReference accionMover;
    [SerializeField] InputActionReference accionMirar;
    [SerializeField] InputActionReference accionCorrer;

    [Header("Velocidades (m/s)")]
    [SerializeField] float velocidadCaminar = 4.5f;
    [SerializeField] float velocidadCorrer = 7.5f;
    [SerializeField] float velocidadAgachado = 2.8f;
    [SerializeField] float gravedad = -20f;

    [Header("Agacharse")]
    [SerializeField] float alturaDePie = 1.8f;
    [SerializeField] float alturaAgachado = 1.0f;
    [SerializeField] float alturaCamaraDePie = 1.6f;
    [SerializeField] float alturaCamaraAgachado = 0.85f;
    [SerializeField] float velocidadTransicionAgachado = 10f;

    [Header("Mirada")]
    [SerializeField] float sensibilidad = 0.12f;
    [SerializeField] float limiteVertical = 85f;

    CharacterController controlador;
    float velocidadVertical;
    float giroVertical;

    public bool EstaAgachado { get; private set; }

    public void ConfigurarReferencias(Transform cam, InputActionReference mover, InputActionReference mirar, InputActionReference correr)
    {
        camara = cam;
        accionMover = mover;
        accionMirar = mirar;
        accionCorrer = correr;
    }

    void Awake()
    {
        controlador = GetComponent<CharacterController>();
        alturaDePie = controlador.height;
    }

    void OnEnable()
    {
        if (accionMover != null) accionMover.action.Enable();
        if (accionMirar != null) accionMirar.action.Enable();
        if (accionCorrer != null) accionCorrer.action.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        ActualizarAgachado();
        Mirar();
        Mover();
    }

    void ActualizarAgachado()
    {
        bool quiereAgacharse = Keyboard.current != null &&
            (Keyboard.current.leftCtrlKey.isPressed || Keyboard.current.cKey.isPressed);

        EstaAgachado = quiereAgacharse;

        float alturaObjetivo = EstaAgachado ? alturaAgachado : alturaDePie;
        controlador.height = Mathf.Lerp(controlador.height, alturaObjetivo, Time.deltaTime * velocidadTransicionAgachado);
        controlador.center = new Vector3(0f, controlador.height * 0.5f, 0f);

        if (camara != null)
        {
            Vector3 posCam = camara.localPosition;
            float camYObjetivo = EstaAgachado ? alturaCamaraAgachado : alturaCamaraDePie;
            posCam.y = Mathf.Lerp(posCam.y, camYObjetivo, Time.deltaTime * velocidadTransicionAgachado);
            camara.localPosition = posCam;
        }
    }

    void Mirar()
    {
        if (accionMirar == null || camara == null) return;

        Vector2 raton = accionMirar.action.ReadValue<Vector2>() * sensibilidad;

        // El cuerpo gira a los lados y solo la cámara mira arriba y abajo.
        transform.Rotate(0f, raton.x, 0f);
        giroVertical = Mathf.Clamp(giroVertical - raton.y, -limiteVertical, limiteVertical);
        camara.localRotation = Quaternion.Euler(giroVertical, 0f, 0f);
    }

    void Mover()
    {
        if (accionMover == null) return;

        Vector2 entrada = accionMover.action.ReadValue<Vector2>();
        float velocidad = EstaAgachado
            ? velocidadAgachado
            : (accionCorrer != null && accionCorrer.action.IsPressed() ? velocidadCorrer : velocidadCaminar);

        // Convierte la tecla pulsada en una dirección según hacia dónde mira el jugador.
        Vector3 direccion = transform.right * entrada.x + transform.forward * entrada.y;
        Vector3 movimiento = direccion * velocidad;

        // La gravedad acumula velocidad hacia abajo mientras el jugador no toca el suelo.
        if (controlador.isGrounded && velocidadVertical < 0f)
        {
            velocidadVertical = -2f;
        }
        velocidadVertical += gravedad * Time.deltaTime;
        movimiento.y = velocidadVertical;

        controlador.Move(movimiento * Time.deltaTime);
    }

    // CharacterController impide mover al jugador directamente: se apaga, se mueve y se enciende.
    public void Teletransportar(Vector3 posicion)
    {
        controlador.enabled = false;
        transform.position = posicion;
        controlador.enabled = true;
        velocidadVertical = 0f;
    }
}
