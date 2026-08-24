using UnityEngine;

// TEMPORARY testing tool - delete or disable once you build a real
// end-of-scene trigger / UI button for advancing witnesses.
// Attach to any object in MainScene. Press N to advance to the next witness pass.
public class DebugWitnessAdvancer : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.N))
        {
            Debug.Log("[Debug] Advancing witness...");
            GameManager.Instance?.AdvanceWitness();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            Debug.Log("[Debug] Restarting run...");
            GameManager.Instance?.RestartRun();
        }
    }
}
