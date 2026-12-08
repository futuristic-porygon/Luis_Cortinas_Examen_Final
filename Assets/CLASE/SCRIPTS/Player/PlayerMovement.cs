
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
    [Networked] private int kills { get; set; }

    public override void FixedUpdateNetwork()
    {
        if (kcc == null) return;

        if (GetInput(out NetworkInfoData input))
        {
            Vector3 localInput = new Vector3(input.movementAxis.x, 0, input.movementAxis.y);

            Vector3 moveDirection = kcc.TransformRotation * localInput;

            float speed = (input.movingBackwards || input.movingOnXAxis) ? walkSpeed : (input.runInputPressed ? runSpeed : walkSpeed);

            if (Object.HasStateAuthority)
            {
                movementAxis = input.movementAxis;
                isRunning = input.runInputPressed && !input.movingBackwards && !input.movingOnXAxis && input.movementAxis.y > 0;
            }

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

    public void SetKills(int value)
    {
        if (!Object.HasStateAuthority) return;

        kills = value;
    }

    public int ReadKills()
    {
        return kills;
    }
}
