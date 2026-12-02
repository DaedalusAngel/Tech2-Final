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
    [SerializeField] Transform target;        // the player

    bool isShooting;

    public void StartShooting()
    {
        if (!isShooting)
        {
            Debug.Log("StartShooting called");
            StartCoroutine(Shoot());
        }
    }

    IEnumerator Shoot()
    {
        isShooting = true;
        animator.SetTrigger("Shoot");

        yield return new WaitForSeconds(drawTime);

        if (arrowPrefab == null || arrowSpawn == null)
        {
            Debug.LogError("EnemyArcher: Arrow Prefab or Arrow Spawn is not assigned!");
            isShooting = false;
            yield break;
        }

        Debug.Log("Arrow fired");
        GameObject arrow = Instantiate(arrowPrefab, arrowSpawn.position, arrowSpawn.rotation);
        Vector3 dir = (target.position + Vector3.up * 1.2f - arrowSpawn.position).normalized;
        arrow.transform.rotation = Quaternion.LookRotation(dir);
        arrow.GetComponent<Rigidbody>().linearVelocity = dir * arrowSpeed;
        Destroy(arrow, 5f);

        yield return new WaitForSeconds(cooldown);
        isShooting = false;
    }
}