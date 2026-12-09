using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponAmmo : MonoBehaviour
{
    [Header("Ammo")]
    [SerializeField] private int MagazineSize = 30;
    [SerializeField] private int StartingReserve = 90;
    [SerializeField] private int MaxReserve = 180;

    [Header("Reload")]
    [SerializeField] private float ReloadTime = 2f;
    [Tooltip("Start reloading automatically when the magazine runs out.")]
    [SerializeField] private bool AutoReloadWhenEmpty = true;

    [Header("UI")]
    [Tooltip("Drag a TextMeshPro text object from your Canvas here.")]
    [SerializeField] private TMP_Text AmmoText;

    public int CurrentAmmo { get; private set; }
    public int ReserveAmmo { get; private set; }
    public bool IsReloading { get; private set; }

    private InputAction reloadAction;
    private Coroutine reloadRoutine;

    private void Awake()
    {
        CurrentAmmo = MagazineSize;
        ReserveAmmo = Mathf.Min(StartingReserve, MaxReserve);
    }

    private void Start()
    {
        // Uses a "Reload" action if your Input Actions asset has one,
        // otherwise falls back to the R key.
        reloadAction = InputSystem.actions.FindAction("Reload");
    }

    private void OnEnable()
    {
        UpdateUI();
    }

    private void OnDisable()
    {
        // Cancel an unfinished reload (e.g. weapon switched or disabled).
        if (reloadRoutine != null)
            StopCoroutine(reloadRoutine);

        reloadRoutine = null;
        IsReloading = false;
    }

    private void Update()
    {
        bool reloadPressed;

        if (reloadAction != null)
            reloadPressed = reloadAction.WasPressedThisFrame();
        else
            reloadPressed = Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;

        if (reloadPressed)
            StartReload();
    }

    /// <summary>
    /// Called by WeaponFire before each shot. Returns true and uses one round if the gun can fire.
    /// </summary>
    public bool TryConsumeRound()
    {
        if (IsReloading)
            return false;

        if (CurrentAmmo <= 0)
        {
            if (AutoReloadWhenEmpty)
                StartReload();
            return false;
        }

        CurrentAmmo--;
        UpdateUI();

        if (CurrentAmmo == 0 && AutoReloadWhenEmpty)
            StartReload();

        return true;
    }

    /// <summary>Public so a touch UI button or a weapon switch can call it too.</summary>
    public void StartReload()
    {
        if (IsReloading) return;
        if (CurrentAmmo >= MagazineSize) return;   // already full
        if (ReserveAmmo <= 0) return;              // nothing to reload with

        reloadRoutine = StartCoroutine(ReloadRoutine());
    }

    private IEnumerator ReloadRoutine()
    {
        IsReloading = true;
        UpdateUI();

        yield return new WaitForSeconds(ReloadTime);

        int needed = MagazineSize - CurrentAmmo;
        int taken = Mathf.Min(needed, ReserveAmmo);

        CurrentAmmo += taken;
        ReserveAmmo -= taken;

        IsReloading = false;
        reloadRoutine = null;
        UpdateUI();
    }

    /// <summary>Call from an ammo pickup: ammoWeapon.AddReserve(30);</summary>
    public void AddReserve(int amount)
    {
        ReserveAmmo = Mathf.Min(ReserveAmmo + amount, MaxReserve);
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (AmmoText == null) return;

        AmmoText.text = IsReloading
            ? "Reloading..."
            : CurrentAmmo + " / " + ReserveAmmo;
    }
}
