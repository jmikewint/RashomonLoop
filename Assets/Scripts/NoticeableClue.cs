using UnityEngine;

// Put this on a trigger collider near/around any VariancePoint object (or standalone).
// When the player enters the trigger, it counts as "noticing" that detail.
// Set the Collider to "Is Trigger" in the Inspector.
[RequireComponent(typeof(Collider))]
public class NoticeableClue : MonoBehaviour
{
    [Tooltip("Should match the related VariancePoint's variancePointId if tied to one")]
    public string clueId;

    public AudioClip noticeSfx;
    public GameObject noticeVfxPrefab;

    private bool triggered = false;

    void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;
        GameManager.Instance?.MarkNoticed(clueId);

        if (noticeSfx != null)
            AudioSource.PlayClipAtPoint(noticeSfx, transform.position);

        if (noticeVfxPrefab != null)
            Instantiate(noticeVfxPrefab, transform.position, Quaternion.identity);
    }
}

// Small static helper so GameManager can trigger a global "you noticed something"
// stinger (screen flash, UI ping, sound) without being coupled to any one UI system.
// Wire PlayGlobalCue up to an actual effect once you build your HUD in Day 4-5.
public static class NoticeCue
{
    public static System.Action OnNotice;

    public static void PlayGlobalCue()
    {
        OnNotice?.Invoke();
    }
}
