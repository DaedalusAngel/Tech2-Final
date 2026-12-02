using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float damageValue = 50f;
    public bool destroyOnHit = true;

    private void OnTriggerEnter(Collider other)
    {
        // Ignore trigger zones (detection areas etc.) and the player.
        if (other.isTrigger || other.CompareTag("Player"))
            return;

        if (other.CompareTag("Enemy"))
        {
            EnemyHealth health = other.GetComponentInParent<EnemyHealth>();
            if (health != null)
                health.TakeDamage(damageValue);
        }

        if (destroyOnHit)
            Destroy(gameObject);
    }
}