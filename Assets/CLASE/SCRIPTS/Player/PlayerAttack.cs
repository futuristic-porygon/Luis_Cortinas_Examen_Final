using UnityEngine;
using Fusion;

public class WeaponPlayer : NetworkBehaviour
{
    [SerializeField] private NetworkObject projectile;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private Transform cameraAndWeaponContainer;
    [SerializeField] private float delay = 0.25f;

    private Camera cameraJugador;

    [Networked] private TickTimer cooldown { get; set; }

    public override void Spawned()
    {
        cameraJugador = GetComponentInChildren<Camera>(true);
    }

    public override void FixedUpdateNetwork()
    {
        if (GetInput(out NetworkInfoData input))
        {
            if (input.shootPressed && cooldown.ExpiredOrNotRunning(Runner))
            {
                
                cooldown = TickTimer.CreateFromSeconds(Runner, delay);

                if (Runner.IsForward)
                {
                    if (Object.HasStateAuthority)
                    {
                        Vector3 spawnPos = shootPoint != null ? shootPoint.position : cameraAndWeaponContainer.position;
                        Quaternion spawnRot = cameraJugador != null ? cameraJugador.transform.rotation : shootPoint.rotation;

                        Runner.Spawn(projectile, spawnPos, spawnRot, Object.InputAuthority);
                    }
                }
            }
        }
    }
}
