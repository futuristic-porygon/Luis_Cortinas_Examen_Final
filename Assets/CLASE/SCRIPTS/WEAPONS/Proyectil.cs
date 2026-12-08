using UnityEngine;
using Fusion;

public class Proyectil : NetworkBehaviour
{
    [SerializeField] private float speed = 30f;
    [SerializeField] private float life = 3f;
    private TickTimer timerNetwork;
    private Rigidbody rbProjectile;
    private SphereCollider sphereCollider;

    [SerializeField] private GameObject bulletEffect;
    [SerializeField] private float particleTimer = 2f;
    [SerializeField] private int damage = 25;

    public override void Spawned()
    {
        timerNetwork = TickTimer.CreateFromSeconds(Runner, life);
        rbProjectile = GetComponent<Rigidbody>();
        sphereCollider = GetComponent<SphereCollider>();
    }

    public override void FixedUpdateNetwork()
    {
        if (!Object.HasStateAuthority) return;
        Debug.Log("Proyectil activo: " + timerNetwork.RemainingTime(Runner));

        Vector3 movement = transform.forward * speed * Runner.DeltaTime;

        if (sphereCollider != null && Physics.SphereCast(rbProjectile.position, sphereCollider.radius, transform.forward, out RaycastHit hit, movement.magnitude))
        {
            CheckHit(hit.collider);
            return;
        }

        rbProjectile.MovePosition(rbProjectile.position + movement);

        //Le puse que se destruyera despues de cierto tiempo
        if (timerNetwork.Expired(Runner))
        {
            Runner.Despawn(Object);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        CheckHit(other);
    }

    private void CheckHit(Collider other)
    {
        if (!Object.HasStateAuthority) return;

        Health health = other.GetComponentInParent<Health>();
        NetworkObject player = other.GetComponentInParent<NetworkObject>();

        if (health != null && player != null && player.InputAuthority != Object.InputAuthority)
        {
            health.TakeDamage(damage, Object.InputAuthority);
        }
        else if (health != null)
        {
            return;
        }

        Runner.Despawn(Object);
    }

    public override void Despawned(NetworkRunner runner, bool wasSubsequent)
    {
        base.Despawned(runner, wasSubsequent);

        //Se instancia el prefab de las particulas solo si choca con algo
        if (timerNetwork.ExpiredOrNotRunning(runner) == false)
        {
            if (bulletEffect != null)
            {
                GameObject effect = Instantiate(bulletEffect, transform.position, Quaternion.LookRotation(-transform.forward));
                Destroy(effect, particleTimer);
            }
        }
    }
}
