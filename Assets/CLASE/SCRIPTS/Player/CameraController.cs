using System;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    /// <summary>
    /// LO que hice para que funcionara porque no pude hacer que el camera controller se encargue de TOODO lo de la camara,
    /// es hacer que el CameraController y el MovementController trabajen en conjunto
    /// este script se encarga de leer el movimiento vertical de la camara y del efecto de caminar/correr.
    /// El MovementController se encarga del movimiento en horizontal porque si no lo hacia de esta manera, el jugador siempre se quedaba
    /// viendo a la misma direccion, lo cual hacia que el jugador estuviera desfasado con la camara y no funcionaba correctamente.
    /// </summary>
    private PlayerCamera playerCamera;
    private InputManager inputManager;

    [SerializeField] private bool moveHead = true;
    [SerializeField] private float walkingSpeed = 1f;
    [SerializeField, Range(0, 0.1f)] private float walkingAmplitude = 0.015f;
    [SerializeField, Range(0, 0.1f)] private float runningAmplitude = 0.015f;
    [SerializeField, Range(0, 15)] private float walkingFrequency = 10.0f;
    [SerializeField, Range(10, 20)] private float runningFrequency = 18f;
    [SerializeField] private float resetPosSpeed = 3.0f;

    private Vector3 startPos;
    private Transform cameraAndWeaponContainer;

    private void Awake()
    {
        startPos = transform.localPosition;
    }

    private void Start()
    {
        inputManager = InputManager.Instance;

        playerCamera = GetComponentInParent<PlayerCamera>();
        cameraAndWeaponContainer = transform.parent;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (!moveHead) return;
        BlobMove();
        ResetPosition();
    }

    private void LateUpdate()
    {
        ApplyNetworkRotation();
    }

    private void ApplyNetworkRotation()
    {
        if (inputManager == null || playerCamera == null || playerCamera.Object == null || !playerCamera.Object.IsValid || cameraAndWeaponContainer == null) return;

        float verticalRotation = inputManager.GetPitch();
        float horizontalRotation = inputManager.GetYaw();

        cameraAndWeaponContainer.rotation = Quaternion.Euler(0f, horizontalRotation, 0f);
        transform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
    }

    private void BlobMove()
    {
        if (inputManager == null || !inputManager.IsMoveInputPressed()) return;

        Vector3 motionOffset = FootStepMotion();

        if (!inputManager.IsMovingBackwards() && !inputManager.IsMovingOnXAxis() && inputManager.WasRunInputPressed())
        {
            motionOffset = RunningFootStepMotion();
        }

        transform.localPosition = startPos + motionOffset;
    }

    private void ResetPosition()
    {
        if (inputManager != null && !inputManager.IsMoveInputPressed())
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, startPos, resetPosSpeed * Time.deltaTime);
        }
    }

    private Vector3 FootStepMotion()
    {
        Vector3 pos = Vector3.zero;
        pos.y = Mathf.Sin(Time.time * walkingFrequency) * walkingAmplitude * walkingSpeed;
        pos.x = Mathf.Cos(Time.time * walkingFrequency / 2) * walkingAmplitude * 2 * walkingSpeed;
        return pos;
    }

    private Vector3 RunningFootStepMotion()
    {
        Vector3 pos = Vector3.zero;
        pos.y = Mathf.Sin(Time.time * runningFrequency) * runningAmplitude * walkingSpeed;
        pos.x = Mathf.Cos(Time.time * runningFrequency / 2) * runningAmplitude * 2 * walkingSpeed;
        return pos;
    }

}
