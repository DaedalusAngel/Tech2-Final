using UnityEngine;
using UnityEngine.AI;

// Put this on the enemy ROOT (same object as EnemyHealth, EnemyAnimation and the NavMeshAgent).
// The player must be tagged "Player" and have the PlayerHealth script.
public class EnemyAttack : MonoBehaviour
{
    [Header("Attack")]
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float attackCooldown = 1.5f;
    [Tooltip("Seconds after the swing starts before the damage lands. Match it to the animation.")]
    [SerializeField] private float damageDelay = 0.4f;

    [Header("Behaviour")]
    [SerializeField] private bool stopWhenInRange = true;
    [SerializeField] private float turnSpeed = 8f;

    private Transform player;
    private PlayerHealth playerHealth;
    private EnemyAnimation enemyAnimation;
    private EnemyHealth enemyHealth;
    private NavMeshAgent agent;
    private float nextAttackTime;

    private void Start()
    {
        enemyAnimation = GetComponent<EnemyAnimation>();
        enemyHealth = GetComponent<EnemyHealth>();
        agent = GetComponent<NavMeshAgent>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject == null)
        {
            Debug.LogWarning("EnemyAttack: no object tagged 'Player' found.", this);
            return;
        }

        player = playerObject.transform;
        playerHealth = playerObject.GetComponentInChildren<PlayerHealth>();
        if (playerHealth == null)
            playerHealth = playerObject.GetComponentInParent<PlayerHealth>();
    }

    private void Update()
    {
        if (player == null || playerHealth == null)
            return;

        if (enemyHealth != null && enemyHealth.IsDead())
            return;

        if (playerHealth.IsDead())
            return;

        bool inRange = DistanceToPlayer() <= attackRange;

        // Stop moving while attacking (only if a NavMeshAgent is driving the enemy).
        if (stopWhenInRange && agent != null && agent.enabled && agent.isOnNavMesh)
            agent.isStopped = inRange;

        if (!inRange)
            return;

        FacePlayer();

        if (Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;

            if (enemyAnimation != null)
                enemyAnimation.PlayAttack();

            Invoke(nameof(DealDamage), damageDelay);
        }
    }

    private void DealDamage()
    {
        if (player == null || playerHealth == null)
            return;

        if (enemyHealth != null && enemyHealth.IsDead())
            return;

        // The player may have moved away during the swing, so check again.
        if (DistanceToPlayer() <= attackRange * 1.3f)
            playerHealth.TakeDamage(damage);
    }

    private float DistanceToPlayer()
    {
        Vector3 offset = player.position - transform.position;
        offset.y = 0f; // ignore height differences
        return offset.magnitude;
    }

    private void FacePlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
    }
}
