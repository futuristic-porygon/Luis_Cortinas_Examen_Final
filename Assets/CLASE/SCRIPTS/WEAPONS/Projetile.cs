using System.Threading.Tasks;
using Fusion;
using UnityEngine;

public class Projetile : NetworkBehaviour
{

    [SerializeField] private float speed = 20f;
    [SerializeField] private float lifeTime = 5f;
    private Rigidbody rb;

    public override void Spawned()
    {
        rb = GetComponent<Rigidbody>();

        if(Object.HasStateAuthority)
            rb.linearVelocity = transform.forward * speed;

        DespawnAfterTime();
    }

    private async void DespawnAfterTime()
    {
        await Task.Delay((int)(lifeTime * 1000));
        if (HasStateAuthority)
            Runner.Despawn(Object);
    }

    public int damage;
    private void OnCollisionEnter(Collision collision)
    {
        if (!HasStateAuthority) return;
        
            if (collision.gameObject.TryGetComponent<Health>(out Health health))
            {
                health.RpcTakeDamage(damage);
            }

            Runner.Despawn(Object);
        
    }

}
