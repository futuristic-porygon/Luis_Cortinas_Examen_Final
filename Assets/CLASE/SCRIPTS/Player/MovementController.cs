using Fusion;
using Fusion.Addons.SimpleKCC;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(GroundCheck))]
public class MovementController : NetworkBehaviour
{
    private InputManager inputManager;
    private Rigidbody rbPlayer;

    [SerializeField] private Animator _animator;
    [SerializeField] private SimpleKCC kcc;

    [Header("Rotation Settings")]
    [SerializeField] private Transform cameraAndWeaponContainer; // Hice una modificacion en la jerarquia (agregue un empty y ahi puse la camara y el arma como hija del arma, aunque pensandolo bien creo que puedo quiatr el empty sin afectar nada)
    [SerializeField] private float mouseSensitivity = 1f;
    [SerializeField] private float minAngleY = -80f;
    [SerializeField] private float maxAngleY = 80f;

    [Header("Shooting")]
    [SerializeField] private NetworkObject projectile;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private float delay = 0.25f;

    [Networked] private TickTimer cooldown { get; set; }
    [SerializeField] private Camera cameraJugador;


    // Esto es para sincronizar la rotacion del jugador con los valores del Fusion
    [Networked] private float verticalRotation { get; set; }
    [Networked] private float horizontalRotation { get; set; }

    public override void Spawned()
    {
        base.Spawned();

        // Si el objeto nos pertenece a nosotros (Cliente Local)
        if (Object.HasInputAuthority)
        {
            // Aseguramos que nuestra cámara esté encendida
            if (cameraJugador != null)
            {
                cameraJugador.gameObject.SetActive(true);

                // También activamos el AudioListener local para escuchar el juego
                AudioListener listener = cameraJugador.GetComponent<AudioListener>();
                if (listener != null) listener.enabled = true;
            }

        }
        // Si el objeto le pertenece a OTRO jugador (Clon de Red)
        else
        {
            // ¡APAGAMOS su cámara! No queremos ver a través de los ojos de otros.
            if (cameraJugador != null)
            {
                cameraJugador.gameObject.SetActive(false);

                // Apagamos su AudioListener para que no se duplique el sonido
                AudioListener listener = cameraJugador.GetComponent<AudioListener>();
                if (listener != null) listener.enabled = false;
            }
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (!Object.HasInputAuthority) return;

        if (GetInput(out NetworkInfoData input))
        {
            RotatePlayer(input);
            Movement(input);

            // MODIFICACIÓN AQUÍ: Agregamos "Runner.IsForward"
            if (input.shootPressed && cooldown.ExpiredOrNotRunning(Runner))
            {
                // Solo mandamos el RPC si es una simulación nueva hacia adelante (evita el bucle de predicción local)
                if (Runner.IsForward && !Runner.IsResimulation)
                {
                    if (shootPoint != null)
                    {
                        RPC_PhysicsShoot(shootPoint.position, shootPoint.rotation);
                    }
                    else
                    {
                        RPC_PhysicsShoot(cameraAndWeaponContainer.position, cameraAndWeaponContainer.rotation);
                    }

                    // Seteamos el cooldown
                    cooldown = TickTimer.CreateFromSeconds(Runner, delay);
                }
            }
        }
        if (inputManager != null && _animator != null)
        {
            _animator.SetBool("IsWalking", inputManager.IsMoveInputPressed());
            _animator.SetBool("IsRunning", inputManager.WasRunInputPressed());
            _animator.SetFloat("WalkingZ", inputManager.GetMoveInput().y);
            _animator.SetFloat("WalkingX", inputManager.GetMoveInput().x);
        }
    }

    private void RotatePlayer(NetworkInfoData input)// Esta es la parte importante que hace que funcione el jugador en sincronia con la camara
    {
        
        horizontalRotation += input.mouseDeltaX * mouseSensitivity * 0.1f;

    
        verticalRotation -= input.mouseDeltaY * mouseSensitivity * 0.1f;
        verticalRotation = Mathf.Clamp(verticalRotation, minAngleY, maxAngleY);

        if (kcc != null)
        {
            kcc.SetLookRotation(verticalRotation, horizontalRotation);
        }

        if (cameraAndWeaponContainer != null)
        {
            cameraAndWeaponContainer.localRotation = Quaternion.Euler(verticalRotation, 0, 0);
        }
    }

    [Rpc(RpcSources.InputAuthority, RpcTargets.StateAuthority)]
    public void RPC_PhysicsShoot(Vector3 shootPos, Quaternion shootRot, RpcInfo info = default)
    {
        // Esto es para que el server instancie correctamente el proyectil
        NetworkObject spawnedProjectile = Runner.Spawn(projectile, shootPos, shootRot, info.Source);
    }


    #region Movimiento

    [SerializeField] private float walkSpeed = 5.5f;
    [SerializeField] private float runSpeed = 7.7f;

    private void Movement(NetworkInfoData input)
    {
        if (kcc == null) return;

        // 1. Creamos el vector de dirección local (W = hacia adelante, S = hacia atrás, etc.)
        Vector3 localInput = new Vector3(input.movementAxis.x, 0, input.movementAxis.y);

        // 2. ¡LA CLAVE!: Multiplicamos la rotación horizontal actual del transform por el input.
        // Esto transforma el vector global a un vector relativo hacia donde el cuerpo está mirando.
        Vector3 moveDirection = transform.rotation * localInput;

        // 3. Le pasamos la dirección corregida al KCC
        kcc.Move(moveDirection * (Time.deltaTime * Speed(input)));
    }

    private float Speed(NetworkInfoData input)
    {
        // Usamos el input de red para determinar la velocidad
        if (input.movingBackwards || input.movingOnXAxis)
        {
            return walkSpeed;
        }
        return input.runInputPressed ? runSpeed : walkSpeed;
    }
    public float ReadNetworkVerticalRotation()
    {
        return verticalRotation;
    }

    #endregion
}