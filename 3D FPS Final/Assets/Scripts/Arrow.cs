using UnityEngine;
using UnityEngine.AI;

public class Arrow : MonoBehaviour
{
    [SerializeField] float damage = 10f;

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Arrow hit " + other.name);

        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();

        if (health != null)
        {
            health.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        // Ignore everything that isn't solid world geometry (enemies, triggers, the bow)
        if (other.isTrigger) return;
        if (other.GetComponentInParent<EnemyHealth>() != null) return;
        if (other.GetComponentInParent<NavMeshAgent>() != null) return;

        Destroy(gameObject);
    }
}