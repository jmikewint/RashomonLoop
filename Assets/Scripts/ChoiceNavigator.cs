using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// Attach to the ChoicePanel object. Give it the same Button array as
// DialogueChoiceMenu's choiceButtons. W/Up moves selection up, S/Down moves
// it down, E/Return confirms. Selecting a button via EventSystem
// automatically triggers ChoiceIndicatorPulse's OnSelect, so the pulsing
// indicator works for keyboard navigation the same way it does for mouse hover.
public class ChoiceNavigator : MonoBehaviour
{
    public Button[] buttons;

    private int currentIndex = 0;

    void OnEnable()
    {
        currentIndex = FirstActiveIndex();
        SelectCurrent();
    }

    void Update()
    {
        if (buttons == null || buttons.Length == 0) return;

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            MoveSelection(-1);
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            MoveSelection(1);
        else if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Return))
            ConfirmSelection();
    }

    int FirstActiveIndex()
    {
        for (int i = 0; i < buttons.Length; i++)
            if (buttons[i] != null && buttons[i].gameObject.activeSelf) return i;
        return 0;
    }

    void MoveSelection(int direction)
    {
        int count = buttons.Length;
        int safety = 0;
        do
        {
            currentIndex = (currentIndex + direction + count) % count;
            safety++;
        }
        while ((buttons[currentIndex] == null || !buttons[currentIndex].gameObject.activeSelf) && safety <= count);

        SelectCurrent();
    }

    void SelectCurrent()
    {
        if (buttons[currentIndex] != null && buttons[currentIndex].gameObject.activeSelf)
            EventSystem.current.SetSelectedGameObject(buttons[currentIndex].gameObject);
    }

    void ConfirmSelection()
    {
        if (buttons[currentIndex] != null && buttons[currentIndex].gameObject.activeSelf)
            buttons[currentIndex].onClick.Invoke();
    }
}
