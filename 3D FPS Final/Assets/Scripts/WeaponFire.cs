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
    [Tooltip("Seconds between shots.")]
    [SerializeField] private float FireRate = 0.15f;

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

    private void Start()
    {
        shootAction = InputSystem.actions.FindAction("Attack");

        if (shootAction == null)
        {
            Debug.LogError("WeaponFire: no 'Attack' action found in the Input Actions asset.", this);
            return;
        }

        shootAction.started += OnAttackButtonPressed;

        // Colliders on the player/weapon, so bullets can ignore them.
        ownColliders = transform.root.GetComponentsInChildren<Collider>();

        if (MuzzleLight != null)
            MuzzleLight.enabled = false;
    }

    private void OnAttackButtonPressed(InputAction.CallbackContext context)
    {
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

        // DEBUG: draws a red line (Scene view) showing the direction the bullet is sent.
        Debug.DrawRay(FirePoint.position, FirePoint.forward * 5f, Color.red, 3f);

        NextFireTime = Time.time + FireRate;

        GameObject newBullet = Instantiate(BulletPrefab, FirePoint.position, FirePoint.rotation);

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
            rb.linearVelocity = FirePoint.forward * ShootForce;
        }

        Destroy(newBullet, BulletLifetime);

        PlayMuzzleFlash();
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

    private void OnDestroy()
    {
        if (shootAction != null)
            shootAction.started -= OnAttackButtonPressed;
    }
}