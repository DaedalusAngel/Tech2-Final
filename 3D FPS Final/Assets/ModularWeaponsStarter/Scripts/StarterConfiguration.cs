using UnityEngine;

namespace ModularWeaponsStarter
{
    /// <summary>Switches between the supplied static native and configured assemblies.</summary>
    public sealed class StarterConfiguration : MonoBehaviour
    {
        [SerializeField] GameObject nativeAssembly;
        [SerializeField] GameObject configuredAssembly;
        [SerializeField] bool configured;

        public bool IsConfigured => configured;
        public void Initialize(GameObject native, GameObject full)
        {
            nativeAssembly = native;
            configuredAssembly = full;
            SetConfigured(false);
        }

        public void SetConfigured(bool value)
        {
            configured = value;
            if (nativeAssembly) nativeAssembly.SetActive(!value);
            if (configuredAssembly) configuredAssembly.SetActive(value);
        }

        void Awake() => SetConfigured(configured);
        void OnValidate() => SetConfigured(configured);
        [ContextMenu("Show native assembly")] public void ShowNative() => SetConfigured(false);
        [ContextMenu("Show configured assembly")] public void ShowConfigured() => SetConfigured(true);
    }
}
