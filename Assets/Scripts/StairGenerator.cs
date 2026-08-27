using UnityEngine;

// Attach to an empty GameObject positioned at the TOP of where the stairs should start.
// Right-click the component in the Inspector (or add a custom editor button) to generate,
// OR just call GenerateStairs() once from Start() during a test run, then remove the script
// and keep the generated steps as static geometry.
public class StairGenerator : MonoBehaviour
{
    public int stepCount = 12;
    public float stepWidth = 4f;
    public float stepHeight = 0.7f;   // how far down each step goes
    public float stepDepth = 1f;      // how far forward each step goes
    public Material stepMaterial;

    [ContextMenu("Generate Stairs")]
    public void GenerateStairs()
    {
        for (int i = 0; i < stepCount; i++)
        {
            GameObject step = GameObject.CreatePrimitive(PrimitiveType.Cube);
            step.name = $"Step_{i}";
            step.transform.parent = transform;
            step.transform.localPosition = new Vector3(0, -stepHeight * i, stepDepth * i);
            step.transform.localScale = new Vector3(stepWidth, 0.3f, stepDepth);

            if (stepMaterial != null)
                step.GetComponent<Renderer>().material = stepMaterial;
        }
    }
}
