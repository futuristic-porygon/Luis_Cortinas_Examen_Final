
using UnityEngine;

public class SuscriptorSonido : MonoBehaviour
{
    public EventoControlador eventController;

    private void OnEnable()
    {
        eventController.evento += Reaccionar;
    }

    private void OnDisable()
    {
        eventController.evento -= Reaccionar;
    }

    private void Reaccionar()
    {
        Debug.Log("Sonidito");
    }
}
