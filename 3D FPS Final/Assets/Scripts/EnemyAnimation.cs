using UnityEngine;
using UnityEngine.AI;

// Put this on the enemy ROOT (the object with the Animator, NavMeshAgent and EnemyHealth).
public class EnemyAnimation : MonoBehaviour
{
    [SerializeField] private float speedDamping = 0.1f;

    private NavMeshAgent agent;
    private Animator animator;
    private Vector3 lastPosition;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        lastPosition = transform.position;
    }

    private void Update()
    {
        if (animator == null)
            return;

        // Speed from how far the enemy actually moved this frame.
        // Works whether a NavMeshAgent or a script moves the enemy.
        float movedSpeed = 0f;
        if (Time.deltaTime > 0f)
        {
            Vector3 delta = transform.position - lastPosition;
            delta.y = 0f; // ignore falling / slopes
            movedSpeed = delta.magnitude / Time.deltaTime;
        }
        lastPosition = transform.position;

        float agentSpeed = (agent != null && agent.enabled) ? agent.velocity.magnitude : 0f;
        float speed = Mathf.Max(movedSpeed, agentSpeed);

        // Drives the Idle <-> Walk <-> Run blend in the Animator Controller.
        animator.SetFloat("Speed", speed, speedDamping, Time.deltaTime);
    }

    // The Starter Assets walk/land clips fire these animation events.
    // They are empty on purpose, so Unity stops warning about a missing receiver.
    // (Play a footstep sound in OnFootstep later if you want.)
    private void OnFootstep(AnimationEvent animationEvent) { }
    private void OnLand(AnimationEvent animationEvent) { }

    // Call these from your other scripts when needed.
    public void PlayAttack()
    {
        if (animator != null)
            animator.SetTrigger("Attack");
    }

    public void PlayHit()
    {
        if (animator != null)
            animator.SetTrigger("Hit");
    }

    public void PlayDeath()
    {
        if (animator != null)
            animator.SetTrigger("Die");
    }
}