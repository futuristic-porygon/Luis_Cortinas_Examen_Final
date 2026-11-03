using UnityEngine;

public class SuscriptorB : MonoBehaviour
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
        Debug.Log("Suscriptor B aqui");

        eventoDinamico.evento -= Reaccionar;
    }
}
