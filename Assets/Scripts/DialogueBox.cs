using UnityEngine;
using TMPro;
using System.Collections;

// Single shared instance in the scene, referenced by PlayerInteractor,
// DialogueChoiceMenu, and BellCutsceneTrigger. Uses TextMeshPro's <mark>
// tag so each wrapped line gets its own tight background box (matching
// the classic "boxed subtitle" look), rather than one big panel behind
// the whole paragraph.
public class DialogueBox : MonoBehaviour
{
    public GameObject panel; // can be fully transparent now - mark tag provides the visible boxes
    public TMP_Text text;

    [Header("Per-line background (hex, with alpha)")]
    public string markColorHex = "#000000CC"; // black at ~80% opacity, matches the reference

    public IEnumerator TypeLineRoutine(string line, float charsPerSecond = 35f)
    {
        panel.SetActive(true);
        string revealed = "";
        float delay = 1f / charsPerSecond;
        foreach (char c in line)
        {
            revealed += c;
            text.text = $"<mark={markColorHex}>{revealed}</mark>";
            yield return new WaitForSeconds(delay);
        }
    }

    public IEnumerator TypeWithGlitchRoutine(string finalLine, float charsPerSecond = 35f)
    {
        yield return TypeLineRoutine(finalLine, charsPerSecond);
        yield return new WaitForSeconds(0.3f);

        int glitchStart = Mathf.Max(0, finalLine.Length - 12);
        string stable = finalLine.Substring(0, glitchStart);
        string tail = finalLine.Substring(glitchStart);

        for (int i = tail.Length; i >= 0; i--)
        {
            string current = stable + tail.Substring(0, i);
            text.text = $"<mark={markColorHex}>{current}</mark>";
            yield return new WaitForSeconds(0.015f);
        }

        yield return new WaitForSeconds(0.15f);

        string revealed = stable;
        foreach (char c in tail)
        {
            revealed += c;
            text.text = $"<mark={markColorHex}>{revealed}</mark>";
            yield return new WaitForSeconds(0.03f);
        }
    }

    public void SetColor(Color c)
    {
        if (text != null) text.color = c;
    }

    public void Hide()
    {
        if (panel != null) panel.SetActive(false);
    }
}