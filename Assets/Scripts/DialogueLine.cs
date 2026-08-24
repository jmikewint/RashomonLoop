using UnityEngine;

// Put this on any NPC/character that speaks a line which differs by witness.
// Hook GetLine() up to whatever dialogue UI/trigger you build (interact prompt, etc).
public class DialogueLine : MonoBehaviour
{
    [TextArea] public string line;

    public void SetLine(string newLine) => line = newLine;
    public string GetLine() => line;
}
