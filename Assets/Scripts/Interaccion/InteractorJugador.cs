using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Lanza un rayo desde la cámara para detectar objetos interactuables con la tecla E.
public class InteractorJugador : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] Transform camara;
    [SerializeField] TMP_Text textoPrompt;
    [SerializeField] float distanciaMaxima = 3.2f;
    [SerializeField] LayerMask capasInteractuables = ~0;

    [Header("Referencias de jugador")]
    [SerializeField] Transform manoExtintor;

    IInteractuable actual;

    public Transform ManoExtintor => manoExtintor;
    public Transform Camara => camara;

    public void Configurar(Transform cam, TMP_Text prompt, Transform mano)
    {
        camara = cam;
        textoPrompt = prompt;
        manoExtintor = mano;
    }

    void Update()
    {
        actual = null;

        if (camara != null)
        {
            Ray rayo = new Ray(camara.position, camara.forward);
            if (Physics.Raycast(rayo, out RaycastHit impacto, distanciaMaxima, capasInteractuables, QueryTriggerInteraction.Collide))
            {
                actual = impacto.collider.GetComponentInParent<IInteractuable>();
            }
        }

        if (textoPrompt != null)
        {
            if (actual != null)
            {
                textoPrompt.text = $"[E] {actual.ObtenerTextoPrompt()}";
                textoPrompt.gameObject.SetActive(true);
            }
            else
            {
                textoPrompt.gameObject.SetActive(false);
            }
        }

        if (actual != null && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            actual.Interactuar(this);
        }
    }
}

