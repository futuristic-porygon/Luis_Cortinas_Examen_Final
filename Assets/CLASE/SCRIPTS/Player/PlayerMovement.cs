using UnityEngine;
using Fusion;
using Fusion.Addons.SimpleKCC;

public class PlayerMovement : NetworkBehaviour
{
    [SerializeField] private SimpleKCC kcc;
    [SerializeField] private Animator animator;
    [SerializeField] private float walkSpeed = 5.5f;
    [SerializeField] private float runSpeed = 7.7f;

    [Networked] private Vector2 movementAxis { get; set; }
    [Networked] private NetworkBool isRunning { get; set; }

    public override void FixedUpdateNetwork()
    {
        // Al igual que la cámara, dejamos que corra tanto en el cliente como en el servidor
        if (kcc == null) return;

        if (GetInput(out NetworkInfoData input))
        {
            Vector3 localInput = new Vector3(input.movementAxis.x, 0, input.movementAxis.y);

            // Usamos la rotación actual del Transform (que el KCC ya rotó en PlayerCamera)
            Vector3 moveDirection = kcc.TransformRotation * localInput;

            float speed = (input.movingBackwards || input.movingOnXAxis) ? walkSpeed : (input.runInputPressed ? runSpeed : walkSpeed);

            if (Object.HasStateAuthority)
            {
                movementAxis = input.movementAxis;
                isRunning = input.runInputPressed && !input.movingBackwards && !input.movingOnXAxis && input.movementAxis.y > 0;
            }

            // Importante: Sin DeltaTime, el KCC se encarga internamente
            kcc.Move(moveDirection * speed);
        }
    }

    public override void Render()
    {
        if (animator == null) return;

        animator.SetBool("IsWalking", movementAxis != Vector2.zero);
        animator.SetBool("IsRunning", isRunning);
        animator.SetFloat("WalkingZ", movementAxis.y);
        animator.SetFloat("WalkingX", movementAxis.x);
    }
}
