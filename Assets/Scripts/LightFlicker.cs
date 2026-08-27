using UnityEngine;

// Attach to any Point Light (hearth, lanterns) for a subtle flickering effect.
// Uses Perlin noise instead of pure random for a smoother, more natural flicker
// rather than jittery strobing.
[RequireComponent(typeof(Light))]
public class LightFlicker : MonoBehaviour
{
    public float baseIntensity = 2f;
    public float flickerAmount = 0.3f;
    public float flickerSpeed = 1.5f;

    private Light lightSource;
    private float noiseOffset;

    void Start()
    {
        lightSource = GetComponent<Light>();
        noiseOffset = Random.Range(0f, 100f); // so multiple lanterns don't flicker in sync
    }

    void Update()
    {
        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed + noiseOffset, 0f);
        lightSource.intensity = baseIntensity + (noise - 0.5f) * 2f * flickerAmount;
    }
}
