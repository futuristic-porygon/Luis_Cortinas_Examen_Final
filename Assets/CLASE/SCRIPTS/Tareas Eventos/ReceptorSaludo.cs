
using UnityEngine;

public class ReceptorSaludo : MonoBehaviour
{
    public EventoSaludo eventoSaludo;

    private void OnEnable()
    {
        eventoSaludo.eventoSaludo += MostrarSaludo;
    }

    private void OnDisable()
    {
        eventoSaludo.eventoSaludo -= MostrarSaludo;
    }

    private void MostrarSaludo()
    {
        Debug.Log("Hola usuario, larga vida a los usuarios.");
    }
}
