using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class VirtualStick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("UI")]
    public RectTransform background;  // Circle area
    public RectTransform handle;      // Knob

    [Header("Tuning")]
    public float radius = 80f;        // Pixels (UI scale)
    public bool snapToTouch = false;  // If true, background jumps to touch pos

    public Vector2 Value { get; private set; }  // (-1..1) per axis

    Canvas _canvas;
    Vector2 _startBgPos;
    bool _dragging;

    void Awake()
    {
        _canvas = GetComponentInParent<Canvas>();
        if (_canvas == null) Debug.LogWarning("VirtualStick needs to be under a Canvas.");
        if (background) _startBgPos = background.anchoredPosition;
        ResetStick();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _dragging = true;
        if (snapToTouch && background)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                background.parent as RectTransform,
                eventData.position,
                eventData.pressEventCamera,
                out Vector2 local);
            background.anchoredPosition = local;
        }
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!background || !handle) return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 local);

        // Clamp to circle
        Vector2 clamped = Vector2.ClampMagnitude(local, radius);
        handle.anchoredPosition = clamped;

        // Normalize to -1..1
        Value = clamped / radius;
        if (Value.magnitude > 1f) Value.Normalize();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _dragging = false;
        ResetStick();
    }

    void ResetStick()
    {
        Value = Vector2.zero;
        if (handle) handle.anchoredPosition = Vector2.zero;
        if (snapToTouch && background) background.anchoredPosition = _startBgPos;
    }
}
