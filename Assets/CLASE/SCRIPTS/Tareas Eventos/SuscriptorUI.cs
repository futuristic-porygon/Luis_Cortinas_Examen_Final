using UnityEngine;

public class SuscriptorUI : MonoBehaviour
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
        Debug.Log("Uisita");
    }
}
