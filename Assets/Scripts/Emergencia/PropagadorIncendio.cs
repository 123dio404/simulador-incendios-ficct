using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Controla la propagación progresiva del fuego y del humo mediante corrutinas y temporizadores.
public class PropagadorIncendio : MonoBehaviour
{
    [Header("Focos por oleadas")]
    [SerializeField] List<Fuego> focosIniciales = new List<Fuego>();
    [SerializeField] List<Fuego> focosPropagacion = new List<Fuego>();
    [SerializeField] List<ZonaHumo> zonasHumo = new List<ZonaHumo>();

    [Header("Tiempos (segundos)")]
    [SerializeField] float intervaloPropagacion = 22f;
    [SerializeField] float intervaloCrecimiento = 10f;
    [SerializeField] float incrementoEscalaPorPaso = 0.06f;

    bool activo;
    bool frenadoPorPuerta;

    public void Configurar(List<Fuego> iniciales, List<Fuego> propagacion, List<ZonaHumo> humos)
    {
        focosIniciales = iniciales;
        focosPropagacion = propagacion;
        zonasHumo = humos;
    }

    public void IniciarPropagacion()
    {
        if (activo) return;
        activo = true;

        foreach (Fuego f in focosIniciales)
        {
            if (f != null) f.Encender();
        }
        foreach (ZonaHumo zh in zonasHumo)
        {
            if (zh != null) zh.Activar();
        }

        StartCoroutine(RutinaPropagacion());
        StartCoroutine(RutinaCrecimiento());
    }

    public void FrenarPropagacionPorPuerta()
    {
        frenadoPorPuerta = true;
    }

    IEnumerator RutinaPropagacion()
    {
        foreach (Fuego foco in focosPropagacion)
        {
            float espera = frenadoPorPuerta ? intervaloPropagacion * 1.8f : intervaloPropagacion;
            yield return new WaitForSeconds(espera);

            if (foco != null && !frenadoPorPuerta)
            {
                foco.Encender();
            }
        }
    }

    IEnumerator RutinaCrecimiento()
    {
        while (activo)
        {
            yield return new WaitForSeconds(intervaloCrecimiento);
            foreach (Fuego f in focosIniciales)
            {
                if (f != null) f.Crecer(incrementoEscalaPorPaso);
            }
            foreach (Fuego f in focosPropagacion)
            {
                if (f != null) f.Crecer(incrementoEscalaPorPaso);
            }
        }
    }
}

