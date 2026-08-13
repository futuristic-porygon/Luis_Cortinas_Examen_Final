using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float minAngleY = -80f;
    [SerializeField] private float maxAngleY = 80f;

    private float yaw;
    private float pitch;
    private bool canLook;
    private static InputManager instance = null;

    public static InputManager Instance { get => instance; private set => instance = value; }

    private PlayerControls playerControls;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Debug.Log("Instance already exists, destroying object");
            Destroy(this.gameObject);
            return;
        }
        else
        {
            instance = this;          
            DontDestroyOnLoad(this.gameObject);            
        }

        playerControls = new PlayerControls();
    }
    private void Update()
    {
        // Solo acumulamos rotaci�n si el cursor est� bloqueado (juego activo)
        if (canLook && Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 mouseDelta = GetMouseDelta();

            yaw += mouseDelta.x * mouseSensitivity * 0.1f;
            pitch -= mouseDelta.y * mouseSensitivity * 0.1f;
            pitch = Mathf.Clamp(pitch, minAngleY, maxAngleY);
        }
    }
    private void OnEnable()
    {       
        if (playerControls == null) playerControls = new PlayerControls();
        playerControls.Enable();
    }

    private void OnDisable()
    {
        playerControls?.Disable();
    }

    public Vector2 GetMoveInput()
    {
        return playerControls.Player.Move.ReadValue<Vector2>();
    }

    public bool IsMoveInputPressed()
    {
        return playerControls.Player.Move.IsPressed();
    }

    public bool WasRunInputPressed()
    {
        return playerControls.Player.Run.IsPressed();
    }

    public bool IsMovingBackwards()
    {
        return playerControls.Player.Move.ReadValue<Vector2>().y < 0;
    }

    public bool IsMovingOnXAxis()
    {
        return playerControls.Player.Move.ReadValue<Vector2>().x != 0;
    }

    public Vector2 GetMouseDelta()
    {
        return playerControls.Player.Look.ReadValue<Vector2>();
    }
    public bool IsShootPressed()
    {
        return playerControls.Player.Fire.IsPressed();
    }
    public void SetRotation(float newYaw, float newPitch)
    {
        yaw = newYaw;
        pitch = Mathf.Clamp(newPitch, minAngleY, maxAngleY);
    }

    public void SetCanLook(bool value)
    {
        canLook = value;
    }

    public float GetYaw() => yaw;
    public float GetPitch() => pitch;
}