
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class EventoDinamico : MonoBehaviour
{
    public event Action evento;

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            evento?.Invoke();
        }
    }
}
