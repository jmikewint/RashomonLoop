using UnityEngine;

// Attach to Mara. Her actual saved Transform in the scene should be her
// resting spot (the reception desk) - this script only overrides that at
// runtime, and only during the specified witness pass, so the bell walk-in
// cutscene has somewhere to walk her FROM without permanently moving her.
public class NpcIntroPositioner : MonoBehaviour
{
    public Transform introStartPosition; // e.g. Mara_Waypoint_1, the corridor start point
    public WitnessId onlyForWitness = WitnessId.Witness1;

    void Start()
    {
        if (GameManager.Instance == null || introStartPosition == null) return;

        if (GameManager.Instance.CurrentWitness == onlyForWitness)
        {
            transform.position = introStartPosition.position;
            transform.rotation = introStartPosition.rotation;
        }
        // Otherwise: leave her at her saved scene position (the desk).
    }
}