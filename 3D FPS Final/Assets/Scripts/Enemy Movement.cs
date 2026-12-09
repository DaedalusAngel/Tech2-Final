using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    enum State { Patrol, Chase, Investigate }

    private Transform target;          // reference only, used for perception checks
    private EnemyArcher archer;
    private NavMeshAgent agent;

    public float speed;
    public float rotationSpeed;

    [Header("Patrol")]
    public Transform[] patrolPoints;   // if empty, he stands at his spawn point
    public float waitTimeAtPoint = 1.5f;

    [Header("Perception")]
    public LayerMask obstacleMask;     // walls/buildings (leave the Player layer out)
    public float sightRange = 15f;
    public float fieldOfView = 110f;
    public float hearingRange = 4f;    // notices you this close, even from behind
    public float eyeHeight = 1.6f;
    public float searchTime = 3f;

    [Header("Archer only")]
    public float shootRange = 15f;

    State state = State.Patrol;
    Vector3 lastKnownPos;
    Vector3 homePos;
    int patrolIndex;
    float waitTimer;

    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
        archer = GetComponent<EnemyArcher>();   // stays null on melee enemies

        agent = GetComponent<NavMeshAgent>();
        agent.speed = speed;
        agent.updateRotation = false;           // we handle rotation ourselves

        homePos = transform.position;
        GoToNextPoint();
    }

    void Update()
    {
        bool sees = CanPerceivePlayer();

        switch (state)
        {
            case State.Patrol:
                if (sees) state = State.Chase;
                else Patrol();
                break;

            case State.Chase:
                if (sees)
                {
                    lastKnownPos = target.position;
                    Chase();
                }
                else
                {
                    // Lost him: go to where he was last seen, not where he is now
                    state = State.Investigate;
                    waitTimer = 0f;
                    agent.isStopped = false;
                    agent.SetDestination(lastKnownPos);
                }
                break;

            case State.Investigate:
                if (sees) { state = State.Chase; break; }
                if (HasArrived())
                {
                    waitTimer += Time.deltaTime;
                    if (waitTimer >= searchTime)
                    {
                        state = State.Patrol;
                        waitTimer = 0f;
                        GoToNextPoint();
                    }
                }
                break;
        }

        // Face the player while chasing/shooting, otherwise face where he's walking
        if (state == State.Chase)
        {
            FaceDirection(target.position - transform.position);
        }
        else
        {
            FaceDirection(agent.desiredVelocity);
        }
    }

    bool CanPerceivePlayer()
    {
        Vector3 eye = transform.position + Vector3.up * eyeHeight;
        Vector3 toPlayer = (target.position + Vector3.up) - eye;
        float dist = toPlayer.magnitude;

        if (dist > sightRange) return false;

        // Hearing: very close counts regardless of facing or walls
        if (dist <= hearingRange) return true;

        // Must be inside the view cone
        if (Vector3.Angle(transform.forward, toPlayer) > fieldOfView * 0.5f) return false;

        // Nothing solid in between
        if (Physics.Raycast(eye, toPlayer.normalized, dist, obstacleMask)) return false;

        return true;
    }

    void Patrol()
    {
        if (HasArrived())
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= waitTimeAtPoint)
            {
                waitTimer = 0f;
                GoToNextPoint();
            }
        }
    }

    void GoToNextPoint()
    {
        agent.isStopped = false;

        if (patrolPoints == null || patrolPoints.Length == 0)
        {
            agent.SetDestination(homePos);
            return;
        }

        agent.SetDestination(patrolPoints[patrolIndex].position);
        patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
    }

    void Chase()
    {
        // Same flat distance check as your original
        Vector3 flatTarget = new Vector3(target.position.x, transform.position.y, target.position.z);
        float flatDist = (flatTarget - transform.position).magnitude;

        bool inShootRange = archer != null && flatDist <= shootRange;

        if (inShootRange)
        {
            agent.isStopped = true;
            archer.StartShooting();   // ignored while already shooting or on cooldown
        }
        else
        {
            agent.isStopped = false;
            agent.SetDestination(target.position);
        }
    }

    bool HasArrived()
    {
        return !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f;
    }

    void FaceDirection(Vector3 direction)
    {
        direction.y = 0;
        if (direction.sqrMagnitude < 0.001f) return;

        Quaternion rotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, rotationSpeed * Time.deltaTime);
    }
}