using UnityEngine;

// Flickers a torch's point light so the firelight feels alive.
[RequireComponent(typeof(Light))]
public class TorchFlicker : MonoBehaviour
{
    [SerializeField] private float baseIntensity = 2f;
    [SerializeField] private float flickerAmount = 0.5f;
    [SerializeField] private float flickerSpeed = 7f;

    private Light _light;
    private float _seed;

    private void Awake()
    {
        _light = GetComponent<Light>();
        _seed = Random.value * 100f;
    }

    private void Update()
    {
        if (_light == null) return;
        float noise = Mathf.PerlinNoise(_seed + Time.time * flickerSpeed, _seed * 0.37f);
        _light.intensity = baseIntensity + (noise - 0.5f) * 2f * flickerAmount;
    }
}
