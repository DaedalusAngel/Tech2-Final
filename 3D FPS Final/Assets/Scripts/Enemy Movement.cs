using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    private Transform target;
    private EnemyArcher archer;

    public float speed;
    public float rotationSpeed;

    [Header("Archer only")]
    public float shootRange = 15f;

    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
        archer = GetComponent<EnemyArcher>();   // stays null on melee enemies
    }

    void Update()
    {
        // Ignore height so he doesn't float or sink toward the player's Y
        Vector3 flatTarget = new Vector3(target.position.x, transform.position.y, target.position.z);
        Vector3 direction = flatTarget - transform.position;

        bool inShootRange = archer != null && direction.magnitude <= shootRange;

        if (inShootRange)
        {
            archer.StartShooting();   // ignored while already shooting or on cooldown
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, flatTarget, speed * Time.deltaTime);
        }

        // Always face the player, including while drawing the bow
        if (direction != Vector3.zero)
        {
            Quaternion rotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, rotationSpeed * Time.deltaTime);
        }
    }
}