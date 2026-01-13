using System;
using Fusion;
using UnityEngine;

public class WeaponHandler : NetworkBehaviour
{

    [SerializeField] private Weapon currentWeapon;
    // Las variables son acciones que guardan metodos
    private Action shoot; // Ahorita no lo estamos usando

    public override void FixedUpdateNetwork()
    {
        if (!HasInputAuthority) return;
        
        if (GetInput(out NetworkInfoData input))
        {
            if (input.shoot)
            {
                currentWeapon.RpcRaycastShoot();
            }
        }      
    }

    public void DropWeapon()
    {
        Debug.Log("Weapon Dropped");
    }

    private void SwitchWeapon()
    {

        switch (currentWeapon.shootType)
        {
            case ShootingType.Raycast:
                shoot = currentWeapon.RpcRaycastShoot;
                break;
            case ShootingType.Rigidbody:
                shoot = currentWeapon.RigidbodyShoot;
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

}
