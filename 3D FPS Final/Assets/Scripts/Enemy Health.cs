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
        // Ignore hits on a dead enemy (also stops the Console spam)
        if (isDead) return;

        hitPoints -= damageAmount;
        Debug.Log(name + " took damage, HP left: " + hitPoints);

        if (hitPoints <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;
        Debug.Log(name + " Die() called");

        if (enemyColl != null)
            enemyColl.enabled = false;

        if (agent != null)
        {
            if (agent.isOnNavMesh)
                agent.isStopped = true;
            agent.enabled = false;
        }

        // Stop a pending arrow and mark the archer as dead
        EnemyArcher archer = GetComponent<EnemyArcher>();
        if (archer != null)
            archer.StopShooting();

        // Disable every other script on this object (movement, attack, etc.)
        foreach (MonoBehaviour script in GetComponents<MonoBehaviour>())
        {
            if (script != this)
                script.enabled = false;
        }

        if (animator != null)
            animator.SetTrigger("Die");

        Destroy(gameObject, destroyDelay);
    }
}