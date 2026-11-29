using UnityEngine;

namespace AtlasTigerTools
{

public class EmissionFlicker : MonoBehaviour
{
    [Header("Renderer Settings")]
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private string emissionProperty = "_EmissionColor";

    [Header("Optional Light")]
    [SerializeField] private Light targetLight;
    [SerializeField] private bool syncLightIntensity = true;
    [SerializeField] private float lightMultiplier = 1f;

    [Header("Intensity Range")]
    [SerializeField] private float minIntensity = 0.5f;
    [SerializeField] private float maxIntensity = 2f;

    [Header("Flicker Speed")]
    [SerializeField] private float flickerSpeed = 0.1f;

    [Header("Emission Color")]
    [SerializeField] private Color emissionColor = Color.white;

    private Material materialInstance;

    private float targetIntensity;
    private float currentIntensity;

    private void Start()
    {
        // Auto-detect Renderer
        if (targetRenderer == null)
        {
            targetRenderer = GetComponent<Renderer>();
        }

        // Auto-detect child Light
        if (targetLight == null)
        {
            targetLight = GetComponentInChildren<Light>();
        }

        // Create material instance
        materialInstance = targetRenderer.material;

        currentIntensity = Random.Range(minIntensity, maxIntensity);
        targetIntensity = currentIntensity;

        InvokeRepeating(nameof(SetNewTargetIntensity), 0f, flickerSpeed);
    }

    private void Update()
    {
        currentIntensity = Mathf.Lerp(currentIntensity, targetIntensity, Time.deltaTime * 10f);

        // Update emission
        Color finalColor = emissionColor * currentIntensity;
        materialInstance.SetColor(emissionProperty, finalColor);

        // Update light intensity
        if (syncLightIntensity && targetLight != null)
        {
            targetLight.intensity = currentIntensity * lightMultiplier;
        }
    }

    private void SetNewTargetIntensity()
    {
        targetIntensity = Random.Range(minIntensity, maxIntensity);
    }

    private void OnDisable()
    {
        CancelInvoke();
    }
}
}