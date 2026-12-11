using UnityEngine;

// Interfaz para objetos con los que el jugador puede interactuar usando la tecla E.
public interface IInteractuable
{
    string ObtenerTextoPrompt();
    void Interactuar(InteractorJugador interactor);
}

