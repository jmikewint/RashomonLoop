using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// Attach to each choice button. Assign a small square Image (positioned to
// the left of the button's label, matching the reference screenshot) that
// fades in/out slowly while this button is hovered or keyboard-selected.
[RequireComponent(typeof(Selectable))]
public class ChoiceIndicatorPulse : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    public Image indicator;
    public float pulseSpeed = 2f;
    public float minAlpha = 0.3f;
    public float maxAlpha = 1f;

    private bool active = false;

    void Start()
    {
        if (indicator != null)
        {
            var c = indicator.color;
            c.a = 0f;
            indicator.color = c;
        }
    }

    void Update()
    {
        if (indicator == null) return;

        var c = indicator.color;
        if (active)
        {
            float t = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
            c.a = Mathf.Lerp(minAlpha, maxAlpha, t);
        }
        else
        {
            c.a = 0f;
        }
        indicator.color = c;
    }

    public void OnPointerEnter(PointerEventData eventData) => active = true;
    public void OnPointerExit(PointerEventData eventData) => active = false;
    public void OnSelect(BaseEventData eventData) => active = true;
    public void OnDeselect(BaseEventData eventData) => active = false;
}
