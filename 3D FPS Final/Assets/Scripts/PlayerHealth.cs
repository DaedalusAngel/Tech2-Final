using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] float hitPoints = 100f;
    [SerializeField] GameObject gameOverPanel;
    public float currentHealth;
    public Slider healthBar;

    bool isDead = false;

    void Start()
    {
        Time.timeScale = 1f;
        currentHealth = hitPoints;

        healthBar.maxValue = hitPoints;
        healthBar.value = currentHealth;

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    public void TakeDamage(float damageAmount)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        healthBar.value = currentHealth;

        if (currentHealth <= 0) Die();
    }

    public bool IsDead()
    {
        return isDead;
    }

    void Die()
    {
        isDead = true;

        // Stop movement first so Move() isn't called on a disabled controller
        var fpc = GetComponent<StarterAssets.FirstPersonController>();
        if (fpc != null) fpc.enabled = false;

        // Use the new defeat screen if the EnemyManager is in the scene
        if (EnemyManager.Instance != null)
        {
            // No shooting while dead (during the short delay before the defeat screen)
            foreach (WeaponFire weapon in GetComponentsInChildren<WeaponFire>(true))
                weapon.enabled = false;

            EnemyManager.Instance.PlayerDied();   // shows the DefeatPanel after a short delay
            return;                               // don't freeze time here, the manager does it
        }

        // Fallback: your original game over panel
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;   // freeze the game behind the menu
    }

    // Hook to the Respawn button
    public void Respawn()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Hook to the Main Menu button
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}