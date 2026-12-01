using UnityEngine;
using UnityEngine.EventSystems;

public class MenuButtonMotion : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler
{
    private RectTransform rect;
    private bool highlighted;
    private bool pressed;

    private void Awake() => rect = (RectTransform)transform;

    private void Update()
    {
        float target = pressed ? 0.97f : highlighted ? 1.045f : 1f;
        rect.localScale = Vector3.Lerp(rect.localScale, Vector3.one * target,
            14f * Time.unscaledDeltaTime);
    }

    public void OnPointerEnter(PointerEventData eventData) => highlighted = true;
    public void OnPointerExit(PointerEventData eventData) { highlighted = false; pressed = false; }
    public void OnPointerDown(PointerEventData eventData) => pressed = true;
    public void OnPointerUp(PointerEventData eventData) => pressed = false;
    public void OnSelect(BaseEventData eventData) => highlighted = true;
    public void OnDeselect(BaseEventData eventData) { highlighted = false; pressed = false; }
}
