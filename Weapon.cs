using System.Collections;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject bulletPrefab;       // Assign your bullet prefab
    public Transform bulletspawn;         // Assign the empty transform at barrel tip
    public float bulletSpeed = 20f;
    public float bulletPrefabLifetime = 3f; // Time before bullet is destroyed

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            FireWeapon();
        }
    }

    private void FireWeapon()
    {
        // Safety checks
        if (bulletPrefab == null || bulletspawn == null || Camera.main == null)
        {
            Debug.LogError("Weapon not setup properly! Assign bulletPrefab, bulletspawn, and make sure the camera is tagged MainCamera.");
            return;
        }

        AudioManager.instance.PlayShoot(); // Play shooting sound

        // Spawn position & rotation
        Vector3 spawnPosition = bulletspawn.position;
        Quaternion spawnRotation = Quaternion.LookRotation(Camera.main.transform.forward);

        // Instantiate the bullet
        GameObject bullet = Instantiate(bulletPrefab, spawnPosition, spawnRotation);

        // Move bullet forward in camera direction
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Camera.main.transform.forward * bulletSpeed;
        }
        else
        {
            Debug.LogError("Bullet prefab missing Rigidbody!");
        }

        // Destroy bullet after a delay
        StartCoroutine(DestroyBulletAfterTime(bullet, bulletPrefabLifetime));
    }

    private IEnumerator DestroyBulletAfterTime(GameObject bullet, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (bullet != null)
            Destroy(bullet);
    }
}
