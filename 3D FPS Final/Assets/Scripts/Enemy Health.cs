using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] float hitPoints = 100f;

    bool isDead = false;
    Collider enemyColl;

    public void TakeDamage(float damageAmount)
    {
        hitPoints -= damageAmount;
    }

    void Awake()
    {
        // Search children too, in case the collider isn't on the root object.
        enemyColl = GetComponentInChildren<Collider>();
    }

    public bool IsDead()
    {
        return isDead;
    }

    private void Update()
    {
        if (hitPoints <= 0 && !isDead)
        {
            isDead = true;

            if (enemyColl != null)
                enemyColl.enabled = false;

            Destroy(gameObject);
        }
    }
}