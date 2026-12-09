using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponFire : MonoBehaviour
{
    [Header("Bullet")]
    [SerializeField] private Transform FirePoint;
    [SerializeField] private GameObject BulletPrefab;
    [SerializeField] private float ShootForce = 40f;
    [SerializeField] private float BulletLifetime = 5f;

    [Header("Fire Rate")]
    [Tooltip("Seconds between shots. 0.1 = about 600 rounds per minute.")]
    [SerializeField] private float FireRate = 0.1f;
    [Tooltip("On: hold the button to keep firing (AR). Off: one shot per click (pistol, shotgun).")]
    [SerializeField] private bool FullAuto = true;

    [Header("Spread / Shotgun")]
    [Tooltip("Bullets fired per shot. 1 for AR and pistol, about 8 for a shotgun.")]
    [SerializeField] private int PelletsPerShot = 1;
    [Tooltip("Random spread in degrees, applied to every bullet. 0 = perfectly accurate.")]
    [SerializeField] private float Spread = 0f;

    [Header("Ammo")]
    [Tooltip("Optional. Leave empty for unlimited ammo. Auto-finds a WeaponAmmo on this object.")]
    [SerializeField] private WeaponAmmo Ammo;

    [Header("Sound")]
    [Tooltip("Played on every shot.")]
    [SerializeField] private AudioClip ShootSound;
    [Range(0f, 1f)]
    [SerializeField] private float ShootVolume = 1f;
    [Tooltip("Random pitch change per shot so rapid fire doesn't sound robotic. 0 = none.")]
    [SerializeField] private float PitchVariation = 0.05f;

    [Header("Muzzle Flash")]
    [Tooltip("Drag the flash PREFAB from the Project window (not an object from the scene).")]
    [SerializeField] private GameObject MuzzleFlashPrefab;
    [Tooltip("Seconds before each spawned flash is removed.")]
    [SerializeField] private float MuzzleFlashLifetime = 0.3f;
    [Tooltip("Optional. A Light placed at the muzzle that briefly flashes.")]
    [SerializeField] private Light MuzzleLight;
    [SerializeField] private float MuzzleLightDuration = 0.04f;

    private float NextFireTime = 0f;
    private InputAction shootAction;
    private Collider[] ownColliders;
    private AudioSource audioSource;

    private void Start()
    {
        // Uses an Audio Source on this object, or adds one automatically.
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;   // 2D: same volume wherever you look

        shootAction = InputSystem.actions.FindAction("Attack");

        if (shootAction == null)
        {
            Debug.LogError("WeaponFire: no 'Attack' action found in the Input Actions asset.", this);
            return;
        }

        if (Ammo == null)
            Ammo = GetComponent<WeaponAmmo>();

        // Colliders on the player/weapon, so bullets can ignore them.
        ownColliders = transform.root.GetComponentsInChildren<Collider>();

        if (MuzzleLight != null)
            MuzzleLight.enabled = false;
    }

    private void OnDisable()
    {
        // Don't leave a flash light stuck on when the weapon is swapped away.
        if (MuzzleLight != null)
            MuzzleLight.enabled = false;
    }

    private void Update()
    {
        if (shootAction == null)
            return;

        // Full auto: fire every FireRate seconds while held.
        // Semi auto: fire once per press.
        bool wantsToFire = FullAuto
            ? shootAction.IsPressed()
            : shootAction.WasPressedThisFrame();

        if (wantsToFire)
            Shoot();
    }

    private void Shoot()
    {
        if (Time.time < NextFireTime)
            return;

        if (FirePoint == null || BulletPrefab == null)
        {
            Debug.LogWarning("WeaponFire: FirePoint or BulletPrefab is not assigned.", this);
            return;
        }

        // Out of ammo or reloading: no shot, no fire-rate delay used.
        // One trigger pull uses ONE round, however many pellets it fires.
        if (Ammo != null && !Ammo.TryConsumeRound())
            return;

        NextFireTime = Time.time + FireRate;

        int pellets = Mathf.Max(1, PelletsPerShot);
        for (int i = 0; i < pellets; i++)
            FireBullet();

        PlayShootSound();
        PlayMuzzleFlash();
    }

    private void FireBullet()
    {
        // Random spread inside a cone around the barrel direction
        Vector2 r = Random.insideUnitCircle * Spread;
        Vector3 direction = FirePoint.rotation * Quaternion.Euler(r.y, r.x, 0f) * Vector3.forward;

        GameObject newBullet = Instantiate(BulletPrefab, FirePoint.position, Quaternion.LookRotation(direction));

        // Stop the bullet from colliding with the player or the weapon itself.
        foreach (Collider bulletCol in newBullet.GetComponentsInChildren<Collider>())
        {
            foreach (Collider ownCol in ownColliders)
            {
                Physics.IgnoreCollision(bulletCol, ownCol);
            }
        }

        if (newBullet.TryGetComponent(out Rigidbody rb))
        {
            rb.linearVelocity = direction * ShootForce;
        }

        Destroy(newBullet, BulletLifetime);
    }

    private void PlayShootSound()
    {
        if (ShootSound == null || audioSource == null)
            return;

        audioSource.pitch = 1f + Random.Range(-PitchVariation, PitchVariation);

        // PlayOneShot lets shots overlap instead of cutting each other off.
        audioSource.PlayOneShot(ShootSound, ShootVolume);
    }

    private void PlayMuzzleFlash()
    {
        // Spawn a fresh flash for every shot, then remove it.
        if (MuzzleFlashPrefab != null)
        {
            GameObject flash = Instantiate(MuzzleFlashPrefab, FirePoint);
            flash.transform.localPosition = Vector3.zero;
            flash.transform.localRotation = Quaternion.identity;
            flash.SetActive(true);

            foreach (ParticleSystem ps in flash.GetComponentsInChildren<ParticleSystem>())
            {
                ps.Play(true);
            }

            Destroy(flash, MuzzleFlashLifetime);
        }

        if (MuzzleLight != null)
        {
            CancelInvoke(nameof(HideMuzzleLight));
            MuzzleLight.enabled = true;
            Invoke(nameof(HideMuzzleLight), MuzzleLightDuration);
        }
    }

    private void HideMuzzleLight()
    {
        MuzzleLight.enabled = false;
    }
}