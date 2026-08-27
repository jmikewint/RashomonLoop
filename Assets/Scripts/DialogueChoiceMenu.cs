using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[System.Serializable]
public class DialogueChoice
{
    [TextArea(1, 2)] public string choiceText;
    [TextArea(2, 4)] public string replyText;
}

// Attach alongside DialogueLine on any NPC.
// Flow: NPC's greeting line types out (panel+text together, via DialogueBox)
// -> choices appear only after typing finishes -> player picks one ->
// reply types out -> converges into the testimony line (glitch-typed if key).
public class DialogueChoiceMenu : MonoBehaviour
{
    [Header("Opening line, shown before choices appear")]
    [TextArea(2, 4)] public string greetingLine = "...";

    [Header("Choices (leave empty to skip straight to testimony after greeting)")]
    public DialogueChoice[] choices;

    [Header("UI refs (shared across all NPCs - assign in scene)")]
    public DialogueBox dialogueBox;
    public GameObject choicePanel;
    public Button[] choiceButtons;
    public Text[] choiceButtonLabels;

    [Header("Colors")]
    public Color normalColor = Color.white;
    public Color keyLineColor = new Color(0.85f, 0.65f, 0.15f);

    [Header("Typing speed")]
    public float charsPerSecond = 35f;

    [HideInInspector] public bool isKeyLine = false;

    private DialogueLine dialogueLine;
    private System.Action onComplete;

    void Awake()
    {
        dialogueLine = GetComponent<DialogueLine>();
    }

    public void BeginConversation(System.Action onConversationComplete)
    {
        onComplete = onConversationComplete;
        choicePanel.SetActive(false);
        StartCoroutine(PlayGreetingThenShowChoices());
    }

    IEnumerator PlayGreetingThenShowChoices()
    {
        dialogueBox.SetColor(normalColor);
        yield return StartCoroutine(dialogueBox.TypeLineRoutine(greetingLine, charsPerSecond));

        if (choices == null || choices.Length == 0)
        {
            yield return new WaitForSeconds(0.4f);
            ShowTestimony();
            yield break;
        }

        choicePanel.SetActive(true);
        for (int i = 0; i < choiceButtons.Length; i++)
        {
            if (i < choices.Length)
            {
                choiceButtons[i].gameObject.SetActive(true);
                choiceButtonLabels[i].text = choices[i].choiceText;
                int index = i;
                choiceButtons[i].onClick.RemoveAllListeners();
                choiceButtons[i].onClick.AddListener(() => SelectChoice(index));
            }
            else
            {
                choiceButtons[i].gameObject.SetActive(false);
            }
        }
    }

    void SelectChoice(int index)
    {
        choicePanel.SetActive(false);
        StartCoroutine(ShowReplyThenTestimony(choices[index].replyText));
    }

    IEnumerator ShowReplyThenTestimony(string reply)
    {
        dialogueBox.SetColor(normalColor);
        yield return StartCoroutine(dialogueBox.TypeLineRoutine(reply, charsPerSecond));

        yield return new WaitForSeconds(0.9f); // let the reply actually land
        dialogueBox.Hide();
        yield return new WaitForSeconds(0.5f); // a breath - she's about to keep talking

        ShowTestimony();
    }

    void ShowTestimony()
    {
        string line = dialogueLine != null ? dialogueLine.GetLine() : "";
        dialogueBox.SetColor(isKeyLine ? keyLineColor : normalColor);

        if (isKeyLine)
            StartCoroutine(dialogueBox.TypeWithGlitchRoutine(line, charsPerSecond));
        else
            StartCoroutine(dialogueBox.TypeLineRoutine(line, charsPerSecond));

        onComplete?.Invoke();
    }
}