using System.Collections;
using UnityEngine;

public class EnemyArcher : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] GameObject arrowPrefab;
    [SerializeField] Transform arrowSpawn;
    [SerializeField] float arrowSpeed = 25f;
    [SerializeField] float cooldown = 3f;
    [SerializeField] float drawTime = 1.5f;   // Load + Hold length, tune to match the clips
    [SerializeField] Transform target;        // the player (auto-found if left empty)

    bool isShooting;
    bool isDead;

    void Start()
    {
        FindTarget();
    }

    void FindTarget()
    {
        if (target != null) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            target = player.transform;
    }

    public void StartShooting()
    {
        if (isDead || isShooting) return;

        // Try again in case the player was spawned after this archer
        FindTarget();
        if (target == null) return;   // nothing to shoot at, so don't start a draw

        StartCoroutine(Shoot());
    }

    // Call this from your death logic (e.g. in Die()) so a dead archer stops shooting
    public void StopShooting()
    {
        isDead = true;
        isShooting = false;
        StopAllCoroutines();
    }

    IEnumerator Shoot()
    {
        isShooting = true;

        if (animator != null)
            animator.SetTrigger("Shoot");

        yield return new WaitForSeconds(drawTime);

        // Re-check everything after the wait, since things can change during the draw
        if (isDead || target == null || arrowPrefab == null || arrowSpawn == null)
        {
            if (arrowPrefab == null || arrowSpawn == null)
                Debug.LogError("EnemyArcher: Arrow Prefab or Arrow Spawn is not assigned!");

            isShooting = false;
            yield break;
        }

        GameObject arrow = Instantiate(arrowPrefab, arrowSpawn.position, arrowSpawn.rotation);

        Vector3 dir = (target.position + Vector3.up * 1.2f - arrowSpawn.position).normalized;
        arrow.transform.rotation = Quaternion.LookRotation(dir);

        Rigidbody rb = arrow.GetComponent<Rigidbody>();
        if (rb != null)
            rb.linearVelocity = dir * arrowSpeed;

        Destroy(arrow, 5f);

        yield return new WaitForSeconds(cooldown);
        isShooting = false;
    }

    void OnDisable()
    {
        // Prevents getting stuck with isShooting = true if the object is disabled mid-shot
        isShooting = false;
    }
}