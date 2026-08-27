using UnityEngine;
using System;

// One entry per witness describing how this object should look/behave
// during that witness's retelling.
[Serializable]
public class WitnessVariant
{
    public WitnessId witness;

    [Header("Presence")]
    public bool isActive = true;

    [Header("Position (optional)")]
    public bool overridePosition = false;
    public Vector3 positionOverride;

    [Header("Dialogue (optional - requires DialogueLine component)")]
    [TextArea] public string dialogueOverride;
    public AudioClip dialogueAudioOverride;
}

// Attach this to: doors, props, NPCs, anything that changes between retellings.
// Configure the 3 witness variants in the Inspector.
public class VariancePoint : MonoBehaviour
{
    [Tooltip("Unique id, e.g. 'safe_drawer', 'window_state', 'npc_bystander'. " +
             "Used to check noticing + build the accusation-screen evidence list.")]
    public string variancePointId;

    public WitnessVariant[] variants = new WitnessVariant[3];

    void Start()
    {
        ApplyForCurrentWitness();
    }

    public void ApplyForCurrentWitness()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning($"[VariancePoint] No GameManager found for {variancePointId} - " +
                              "did you start from the Boot scene?");
            return;
        }

        var current = GameManager.Instance.CurrentWitness;

        foreach (var v in variants)
        {
            if (v.witness != current) continue;

            gameObject.SetActive(v.isActive);
            if (!v.isActive) return; // nothing else to apply if it's hidden

            if (v.overridePosition)
                transform.position = v.positionOverride;

            var dialogue = GetComponent<DialogueLine>();
            if (dialogue != null)
            {
                if (!string.IsNullOrEmpty(v.dialogueOverride))
                    dialogue.SetLine(v.dialogueOverride);
                if (v.dialogueAudioOverride != null)
                    dialogue.SetAudio(v.dialogueAudioOverride);
            }
            return;
        }
    }
}
