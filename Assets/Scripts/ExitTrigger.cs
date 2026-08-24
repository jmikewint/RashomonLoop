using UnityEngine;

// Attach to a trigger collider positioned at your exit door.
// When the player walks through it, advances to the next witness pass
// (or loads the Accusation scene after Witness3).
[RequireComponent(typeof(Collider))]
public class ExitTrigger : MonoBehaviour
{
    public float delayBeforeAdvance = 0.3f; // small buffer so it doesn't feel instant/jarring
    private bool triggered = false;

    void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;
        Invoke(nameof(Advance), delayBeforeAdvance);
    }

    void Advance()
    {
        GameManager.Instance?.AdvanceWitness();
    }
}
