using UnityEngine;
using UnityEngine.InputSystem;

public class Flashlight : MonoBehaviour
{
    [Tooltip("The Spot Light to toggle. Leave empty to use a Light on this object or its children.")]
    [SerializeField] private Light FlashLight;

    [SerializeField] private bool StartOn = false;

    [Tooltip("Key used if your Input Actions asset has no 'Flashlight' action.")]
    [SerializeField] private Key FallbackKey = Key.F;

    [Tooltip("Optional. A click sound played when toggling.")]
    [SerializeField] private AudioSource ClickSound;

    private InputAction flashlightAction;

    private void Start()
    {
        if (FlashLight == null)
            FlashLight = GetComponentInChildren<Light>();

        if (FlashLight == null)
        {
            Debug.LogError("Flashlight: no Light found. Assign a Spot Light.", this);
            enabled = false;
            return;
        }

        // Uses a "Flashlight" action if your Input Actions asset has one,
        // otherwise falls back to the F key.
        flashlightAction = InputSystem.actions.FindAction("Flashlight");

        FlashLight.enabled = StartOn;
    }

    private void Update()
    {
        bool pressed;

        if (flashlightAction != null)
            pressed = flashlightAction.WasPressedThisFrame();
        else
            pressed = Keyboard.current != null && Keyboard.current[FallbackKey].wasPressedThisFrame;

        if (pressed)
            Toggle();
    }

    // Public so a touch UI button can call it too.
    public void Toggle()
    {
        FlashLight.enabled = !FlashLight.enabled;

        if (ClickSound != null)
            ClickSound.Play();
    }
}
