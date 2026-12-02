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
        Debug.Log(name + " took damage, HP left: " + (hitPoints - damageAmount));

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
        Debug.Log(name + " Die() called");

        if (enemyColl != null)
            enemyColl.enabled = false;

        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        // Stop a pending arrow. The coroutine runs on EnemyArcher, so stop it there.
        EnemyArcher archer = GetComponent<EnemyArcher>();
        if (archer != null)
            archer.StopAllCoroutines();

        foreach (MonoBehaviour script in GetComponents<MonoBehaviour>())
        {
            if (script != this)
                script.enabled = false;
        }

        if (animator != null)
        {
            animator.SetTrigger("Die");
        }

        Destroy(gameObject, destroyDelay);
    }
}