using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance { get; private set; }

    [Header("Enemies")]
    [Tooltip("Every active object with this tag at the start counts as an enemy.")]
    [SerializeField] private string EnemyTag = "Enemy";

    [Header("UI")]
    [Tooltip("Text that shows how many enemies are left.")]
    [SerializeField] private TMP_Text EnemyCountText;
    [Tooltip("{0} = enemies left, {1} = total enemies at the start.")]
    [SerializeField] private string CountFormat = "Enemies left: {0}";
    [Tooltip("The victory screen panel. It is hidden until the last enemy dies.")]
    [SerializeField] private GameObject VictoryPanel;
    [Tooltip("The defeat screen panel. It is hidden until the player dies.")]
    [SerializeField] private GameObject DefeatPanel;

    [Header("End Screens")]
    [Tooltip("Seconds to wait after the last kill, so you can see the death.")]
    [SerializeField] private float VictoryDelay = 1.5f;
    [Tooltip("Seconds to wait after the player dies before the defeat screen.")]
    [SerializeField] private float DefeatDelay = 1.5f;
    [Tooltip("Exact scene name used by the Main Menu button (must be in Build Settings).")]
    [SerializeField] private string MainMenuSceneName = "MainMenu";
    [Tooltip("Objects hidden when the game ends (victory or defeat), e.g. the reticle, ammo text, weapon holder.")]
    [SerializeField] private GameObject[] HideOnVictory;
    [Tooltip("Scripts turned off when the game ends (victory or defeat), e.g. HideCursor and the player controller.")]
    [SerializeField] private MonoBehaviour[] DisableOnVictory;

    private readonly List<GameObject> enemies = new List<GameObject>();
    private readonly HashSet<GameObject> dead = new HashSet<GameObject>();
    private int totalEnemies;
    private bool victoryTriggered;
    private bool defeatTriggered;
    private float checkTimer;

    public int EnemiesLeft => enemies.Count;
    private bool GameEnded => victoryTriggered || defeatTriggered;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;   // in case a previous run ended frozen

        if (VictoryPanel != null) VictoryPanel.SetActive(false);
        if (DefeatPanel != null) DefeatPanel.SetActive(false);
    }

    private void Start()
    {
        foreach (GameObject go in GameObject.FindGameObjectsWithTag(EnemyTag))
            enemies.Add(go);

        totalEnemies = enemies.Count;

        if (totalEnemies == 0)
            Debug.LogWarning("EnemyManager: no active objects with the tag '" + EnemyTag + "' found.", this);

        UpdateUI();
    }

    private void Update()
    {
        // Light polling: catches enemies that were destroyed or switched off.
        checkTimer += Time.deltaTime;
        if (checkTimer >= 0.25f)
        {
            checkTimer = 0f;
            Recount();
        }
    }

    /// <summary>Call this for enemies spawned later: EnemyManager.Instance.Register(newEnemy);</summary>
    public void Register(GameObject enemy)
    {
        if (enemy == null || enemies.Contains(enemy)) return;

        enemies.Add(enemy);
        totalEnemies++;
        UpdateUI();
    }

    /// <summary>
    /// Optional: call from the enemy's Die() so it counts instantly,
    /// even if the dead body stays in the scene.
    /// </summary>
    public void ReportDeath(GameObject enemy)
    {
        dead.Add(enemy);
        Recount();
    }

    /// <summary>Call this from PlayerHealth when the player's health reaches 0.</summary>
    public void PlayerDied()
    {
        if (GameEnded) return;   // already won or already lost

        defeatTriggered = true;
        StartCoroutine(EndGameRoutine(DefeatPanel, DefeatDelay));
    }

    private void Recount()
    {
        enemies.RemoveAll(e => e == null || !e.activeInHierarchy || dead.Contains(e));
        UpdateUI();

        if (!GameEnded && totalEnemies > 0 && enemies.Count == 0)
        {
            victoryTriggered = true;
            StartCoroutine(EndGameRoutine(VictoryPanel, VictoryDelay));
        }
    }

    private void UpdateUI()
    {
        if (EnemyCountText != null)
            EnemyCountText.text = string.Format(CountFormat, enemies.Count, totalEnemies);
    }

    private IEnumerator EndGameRoutine(GameObject panel, float delay)
    {
        yield return new WaitForSeconds(delay);

        foreach (GameObject go in HideOnVictory)
            if (go != null) go.SetActive(false);

        foreach (MonoBehaviour mb in DisableOnVictory)
            if (mb != null) mb.enabled = false;

        if (panel != null)
            panel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;   // freeze the game behind the end screen
    }

    // Hook these up to the buttons' On Click events (both screens can share them).
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(MainMenuSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}