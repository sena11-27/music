using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(SphereCollider))]
public class Cannonball : MonoBehaviour
{
    [Header("性能")]
    public float launchForce = 50f; 
    public GameObject explosionPrefab;

    private Rigidbody rb;
    private bool hasExploded = false;


    void Start()
    {
        rb = GetComponent<Rigidbody>();

        
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;

            
            rb.AddForce(transform.forward * launchForce, ForceMode.Impulse);
        }
    }

    void Update()
    {
        if (!hasExploded && transform.position.y <= -15.0f)
        {
            Explode();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!hasExploded)
        {
            Explode();
        }
    }

    void Explode()
    {
        hasExploded = true;

        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }
}