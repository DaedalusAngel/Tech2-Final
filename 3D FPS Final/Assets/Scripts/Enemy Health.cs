using UnityEngine;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] float hitPoints = 100f;
    [SerializeField] float destroyDelay = 5f;

    bool isDead = false;
    Collider enemyColl;
    Animator animator;
    NavMeshAgent agent;

    void Awake()
    {
        // Search children too, in case these aren't on the root object.
        enemyColl = GetComponentInChildren<Collider>();
        animator = GetComponentInChildren<Animator>();
        agent = GetComponent<NavMeshAgent>();
    }

    public bool IsDead()
    {
        return isDead;
    }

    public void TakeDamage(float damageAmount)
    {
        if (isDead) return;

        hitPoints -= damageAmount;

        if (hitPoints <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;

        if (enemyColl != null)
            enemyColl.enabled = false;

        // Stop movement
        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        // Switch off every other script on the enemy (AI, attack, animation)
        foreach (MonoBehaviour script in GetComponents<MonoBehaviour>())
        {
            if (script != this)
                script.enabled = false;
        }

        // Play death animation
        if (animator != null)
        {
            animator.ResetTrigger("Attack");
            animator.SetTrigger("Die");
        }

        Destroy(gameObject, destroyDelay);
    }
}