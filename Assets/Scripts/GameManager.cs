using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public enum WitnessId { Witness1 = 0, Witness2 = 1, Witness3 = 2 }

// Persistent singleton. Lives across scene reloads.
// Put this on an empty GameObject in a "Boot" scene that loads first,
// OR just put it in MainScene - Awake() will guard against duplicates
// when the scene reloads on each witness pass.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Scene names - must match File > Build Settings exactly")]
    public string mainSceneName = "MainScene";
    public string accusationSceneName = "Accusation";

    [Header("Answer key for this build")]
    public WitnessId trueLiar = WitnessId.Witness2;

    [Header("Win condition tuning")]
    [Tooltip("How many of the 6 variance points the player must have noticed to win, even with the right accusation")]
    public int requiredNoticesToWin = 3;

    public WitnessId CurrentWitness { get; private set; } = WitnessId.Witness1;

    private HashSet<string> noticedClueIds = new HashSet<string>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void MarkNoticed(string clueId)
    {
        if (string.IsNullOrEmpty(clueId)) return;
        if (noticedClueIds.Add(clueId))
        {
            Debug.Log($"[GameManager] Noticed: {clueId} ({noticedClueIds.Count} total)");
            NoticeCue.PlayGlobalCue(); // small stinger/flash - see NoticeableClue.cs
        }
    }

    public bool WasNoticed(string clueId) => noticedClueIds.Contains(clueId);
    public int NoticedCount => noticedClueIds.Count;

    // Call this from a trigger/UI at the end of each witness pass
    public void AdvanceWitness()
    {
        if (CurrentWitness == WitnessId.Witness3)
        {
            SceneManager.LoadScene(accusationSceneName);
            return;
        }
        CurrentWitness = (WitnessId)((int)CurrentWitness + 1);
        SceneManager.LoadScene(mainSceneName);
    }

    public void RestartRun()
    {
        CurrentWitness = WitnessId.Witness1;
        noticedClueIds.Clear();
        SceneManager.LoadScene(mainSceneName);
    }
}
