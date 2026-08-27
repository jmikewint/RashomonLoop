using UnityEngine;
using UnityEngine.UI;

// Put this on your Accusation scene's UI canvas.
// Wire 3 buttons (one per witness) to call Accuse(0), Accuse(1), Accuse(2).
public class AccusationController : MonoBehaviour
{
    [Tooltip("Assign a UI Text or TMP_Text (swap the type if you're using TextMeshPro)")]
    public Text resultText;

    [Header("Epilogue")]
    public GameObject epiloguePanel;
    public Text epilogueText;
    [TextArea(4, 8)]
    public string epilogueReveal =
        "Edmund Voss drowned off this coast twenty years ago - or so everyone believed. " +
        "He came back older, changed, calling himself a guest in the inn he once owned, " +
        "watching the woman who'd rebuilt her life on his death. He had a son nobody knew " +
        "about. That son had spent his whole life being told his father was dead. On the " +
        "stairs that night, one of them finally said so out loud.";

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (epiloguePanel != null) epiloguePanel.SetActive(false);
    }

    public void Accuse(int witnessIndex)
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("[AccusationController] No GameManager instance found.");
            return;
        }

        var chosen = (WitnessId)witnessIndex;
        bool correctPick = chosen == GameManager.Instance.trueLiar;
        int noticed = GameManager.Instance.NoticedCount;
        int required = GameManager.Instance.requiredNoticesToWin;

        bool won = correctPick && noticed >= required;

        if (won)
        {
            resultText.text = $"You caught it. {chosen} was lying — and you actually saw it happen ({noticed} details noticed).";
        }
        else if (correctPick)
        {
            resultText.text = $"Right name, wrong reasons. You only noticed {noticed}/{required} needed details — a guess, not a read.";
        }
        else
        {
            resultText.text = "Wrong. Trust no one — including your own memory of what you just played.";
        }

        Invoke(nameof(ShowEpilogue), 2.5f);
    }

    void ShowEpilogue()
    {
        if (epiloguePanel != null) epiloguePanel.SetActive(true);
        if (epilogueText != null) epilogueText.text = epilogueReveal;
    }

    public void Restart()
    {
        GameManager.Instance?.RestartRun();
    }
}
