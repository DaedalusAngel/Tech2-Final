using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] float hitPoints = 100f;
    public float currentHealth;
    public Slider healthBar;

    bool isDead = false;
    Collider playerColl;

    void Start()
    {
        currentHealth = hitPoints;

        healthBar.maxValue = hitPoints;
        healthBar.value = currentHealth;
    }

    void Awake()
    {
        playerColl = GetComponent<Collider>();
    }

    public void TakeDamage(float damageAmount)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        healthBar.value = currentHealth;
    }

    public bool IsDead()
    {
        return isDead;
    }

    private void Update()
    {
        if (currentHealth <= 0 && !isDead)
        {
            isDead = true;

            if (playerColl != null)
            {
                playerColl.enabled = false;
            }

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}