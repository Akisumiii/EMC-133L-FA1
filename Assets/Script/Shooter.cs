using UnityEngine;

public class Shooter : MonoBehaviour
{
    public GameObject projectilePrefab; // assign in Inspector
    public Transform shootPoint;        // where projectile spawns
    public float shootForce = 10f;      // strength of shot

    void Update()
    {
        // Press Space or Left Mouse Button
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        // Create projectile
        GameObject projectile = Instantiate(projectilePrefab, shootPoint.position, shootPoint.rotation);

        // Add Rigidbody force
        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        if (rb != null)
        {
            // Launch forward
            rb.AddForce(shootPoint.forward * shootForce, ForceMode.Impulse);
        }
    }
}
