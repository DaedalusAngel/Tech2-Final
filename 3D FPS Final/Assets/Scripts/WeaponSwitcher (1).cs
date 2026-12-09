using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponSwitcher : MonoBehaviour
{
    [Tooltip("Drag your weapon objects here. Order = number keys: element 0 = key 1, element 1 = key 2, etc.")]
    [SerializeField] private GameObject[] Weapons;

    [Tooltip("Which weapon is equipped at the start (0 = first in the list).")]
    [SerializeField] private int StartingWeapon = 0;

    [Tooltip("Minimum seconds between swaps.")]
    [SerializeField] private float SwapCooldown = 0.25f;

    [Tooltip("Switch weapons with the mouse wheel.")]
    [SerializeField] private bool ScrollToSwitch = true;

    private int current = -1;
    private float nextSwapTime = 0f;

    public int CurrentIndex => current;

    private void Start()
    {
        if (Weapons == null || Weapons.Length == 0)
        {
            Debug.LogError("WeaponSwitcher: no weapons assigned.", this);
            enabled = false;
            return;
        }

        Select(Mathf.Clamp(StartingWeapon, 0, Weapons.Length - 1), true);
    }

    private void Update()
    {
        // Number keys 1-9
        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            int count = Mathf.Min(Weapons.Length, 9);
            for (int i = 0; i < count; i++)
            {
                Key key = (Key)((int)Key.Digit1 + i);
                if (kb[key].wasPressedThisFrame)
                    Select(i);
            }
        }

        // Mouse wheel
        if (ScrollToSwitch && Mouse.current != null)
        {
            float scroll = Mouse.current.scroll.ReadValue().y;
            if (scroll > 0.1f) NextWeapon();
            else if (scroll < -0.1f) PreviousWeapon();
        }
    }

    // Public so touch UI buttons can call these too.
    public void NextWeapon() { Select((current + 1) % Weapons.Length); }

    public void PreviousWeapon() { Select((current - 1 + Weapons.Length) % Weapons.Length); }

    public void Select(int index) { Select(index, false); }

    private void Select(int index, bool force)
    {
        if (index < 0 || index >= Weapons.Length) return;
        if (!force && (index == current || Time.time < nextSwapTime)) return;

        for (int i = 0; i < Weapons.Length; i++)
        {
            if (Weapons[i] != null)
                Weapons[i].SetActive(i == index);
        }

        current = index;
        nextSwapTime = Time.time + SwapCooldown;
    }
}
