
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class EventoSaludo : MonoBehaviour
{
    public event Action eventoSaludo;

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            eventoSaludo?.Invoke();
        }
    }
}
