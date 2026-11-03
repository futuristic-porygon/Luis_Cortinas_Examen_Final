using UnityEngine;

public class SuscriptorA : MonoBehaviour
{
    public EventoDinamico eventoDinamico;

    private void OnEnable()
    {
        eventoDinamico.evento += Reaccionar;
    }

    private void OnDisable()
    {
        eventoDinamico.evento -= Reaccionar;
    }

    private void Reaccionar()
    {
        Debug.Log("Suscriptor A aqui");
    }
}
