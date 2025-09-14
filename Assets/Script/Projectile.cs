using UnityEngine;

public class Projectile : MonoBehaviour
{
    void Start()
    {
        // Destroy projectile after 5 seconds
        Destroy(gameObject, 5f);
    }
}
