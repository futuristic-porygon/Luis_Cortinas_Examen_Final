
using Fusion;
using UnityEngine;

public class Health : NetworkBehaviour
{
    [SerializeField] private int maxHealth;
    [Networked] public int _actualHealth { get; private set; }

    public override void Spawned()
    {
        if (HasStateAuthority)
            _actualHealth = maxHealth;
    }

    public void TakeDamage(int damage, PlayerRef attacker)
    {
        if (!HasStateAuthority) return;
        _actualHealth -= damage;
        if (_actualHealth <= 0)
        {
            KillFeed killFeed = FindFirstObjectByType<KillFeed>();
            PhotonManager photonManager = PhotonManager.Instance;

            if (photonManager != null)
            {
                int attackerNumber = photonManager.GetPlayerNumber(attacker);
                int victimNumber = photonManager.GetPlayerNumber(Object.InputAuthority);

                photonManager.AddPlayerKill(attacker);

                if (killFeed != null)
                {
                    killFeed.RPC_ShowKill(attackerNumber, victimNumber);
                }

                photonManager.RespawnPlayer(Object.InputAuthority);
            }

            Runner.Despawn(Object);
        }
    }
}
