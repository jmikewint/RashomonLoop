using UnityEngine;
using System;

[Serializable]
public class LightingVariant
{
    public WitnessId witness;
    public Color lightColor = Color.white;
    [Range(0f, 3f)] public float intensity = 1f;
    [Tooltip("X rotation controls sun angle - lower = later in day / more dramatic shadows")]
    public Vector3 rotationEuler;
}

// Attach to your Directional Light. Applies a different color/intensity/angle
// per witness, implying each one remembers a different time of day.
[RequireComponent(typeof(Light))]
public class LightingVariancePoint : MonoBehaviour
{
    public string variancePointId = "lighting_time";
    public LightingVariant[] variants = new LightingVariant[3];

    void Start()
    {
        ApplyForCurrentWitness();
    }

    public void ApplyForCurrentWitness()
    {
        if (GameManager.Instance == null) return;
        var current = GameManager.Instance.CurrentWitness;
        var light = GetComponent<Light>();

        foreach (var v in variants)
        {
            if (v.witness != current) continue;
            light.color = v.lightColor;
            light.intensity = v.intensity;
            transform.rotation = Quaternion.Euler(v.rotationEuler);
            return;
        }
    }
}
