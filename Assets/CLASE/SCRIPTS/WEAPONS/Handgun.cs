using Fusion;
using UnityEngine;

public class Handgun : Weapon
{
    [SerializeField] private NetworkPrefabRef bullet;
    [SerializeField] private Transform firePoint;


    public override void RigidbodyShoot()
    {
        if (!HasInputAuthority) return;
        RpcRequestRigidbodyShoot(firePoint.position,firePoint.rotation);
    }

    [Rpc(RpcSources.InputAuthority,RpcTargets.StateAuthority)]
    private void RpcRequestRigidbodyShoot(Vector3 pos,Quaternion rot, RpcInfo info = default)
    {
        NetworkObject _bullet = Runner.Spawn(bullet,pos,rot, info.Source);
        if(_bullet.TryGetComponent(out Projetile projetile))
        {
            projetile.damage = damage;
        }
    }

    [Rpc(RpcSources.InputAuthority,RpcTargets.All)]
    public override void RpcRaycastShoot()
    {
        if (Physics.Raycast(cameraPos.position,cameraPos.forward, out hitInfo, range,hitLayers))
        {
            Debug.Log("Hit " + hitInfo.collider.name);

            if(hitInfo.collider.TryGetComponent<Health>(out Health health))
            {
                health.RpcTakeDamage((int)damage);
            }
            else
            {
                Debug.Log("No health component found on " + hitInfo.collider.name);
            }

        }
    }

    public override void Reload()
    {
        
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(cameraPos.position, cameraPos.forward * range);
    }


}
