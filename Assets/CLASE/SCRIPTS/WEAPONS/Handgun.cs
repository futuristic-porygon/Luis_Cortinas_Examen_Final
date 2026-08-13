using Fusion;
using UnityEngine;

public class Handgun : Weapon
{
    [SerializeField] private Transform firePoint;
    [SerializeField] private LayerMask targetLayer;
    [SerializeField] private float raycastRange = 50f;
    [SerializeField] private float projectileForce = 20f;
    private void Start()
    {
        actualAmmo = magazineSize;
    }

    public void Shoot()
    {
        if (actualAmmo <= 0)
        {
            Debug.Log($"Presiona R para recargar");
            return;
        }

        actualAmmo--;

        // Evaluamos el enum exacto de tu código base
        switch (shootType)
        {
            case ShootType.Raycast:
                RaycastShoot();
                break;
            case ShootType.Physic:
                PhysicShoot();
                break;
        }
    }   
    public override void RaycastShoot()
    {

        Ray ray = new Ray(firePoint.position, firePoint.forward);
        RaycastHit hit;

      
        if (Physics.Raycast(ray, out hit, raycastRange, targetLayer))
        {
            Debug.Log($"{hit.collider.gameObject.name}");
        }
        else
        {
            Debug.Log("No se detectó ningún objeto en la capa objetivo.");
        }
    }

    public override void PhysicShoot()
    {

        GameObject spawnedProjectile = Instantiate(projectile, firePoint.position, firePoint.rotation);

        Rigidbody rb = spawnedProjectile.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(firePoint.forward * projectileForce, ForceMode.Impulse);            
        }
    }

    public override void Reload()
    {
        actualAmmo = magazineSize;
    }

    private void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            Reload();
        }
    }
}