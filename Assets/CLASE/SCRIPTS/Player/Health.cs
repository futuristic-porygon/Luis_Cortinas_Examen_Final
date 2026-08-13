using Fusion;
using UnityEngine;

public class Health : NetworkBehaviour
{
    [SerializeField] private int maxHealth;
    /// <summary>
    /// Para una variable networked es necesaria el get set
    /// La propiedad Networked hace que Photon sincronice este valor desde el server/Host/ State Authority hacia el resto de clientes
    /// Nos pide la obtencion para que los demas clientes puedan obtener el mismo valor, pero la modificacion sigue siendo privado
    /// Una regla no escrita para variables de red, es usar guion bajo al inicio, al final o entre cada palabra
    /// </summary>

    [Networked] public int _actualHealth { get; private set; }

    public override void Spawned()
    {
        if (HasStateAuthority)// Si hay autoridad de State/Host/Server
            _actualHealth = maxHealth;
    }

    public void TakeDamage(int damage, PlayerRef attacker)
    {
        if (!HasStateAuthority) return;//Esto lo hice para que solo el host tenga el permiso de modificar la vida y no haya conflictos

        _actualHealth -= damage;

        if (_actualHealth <= 0)
        {
            KillFeed killFeed = FindFirstObjectByType<KillFeed>();

            if (killFeed != null)
            {
                killFeed.RPC_ShowKill(attacker.PlayerId, Object.InputAuthority.PlayerId); //esto para ver quien fue el que mato a quien
            }

            PhotonManager photonManager = Runner.GetComponent<PhotonManager>();

            if (photonManager != null)
            {
                photonManager.RespawnPlayer(Object.InputAuthority);// Esto es un void del photonManager para respawnear al jugador cuando la vida es 0
            }

            Runner.Despawn(Object);
        }
    }
}

  
