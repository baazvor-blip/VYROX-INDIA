using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MobileJoystick : MonoBehaviour,
    IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform background;
    public RectTransform handle;

    public float handleRange = 50f;

    private void Start()
    {
        ResetJoystick();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 position;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background,
            eventData.position,
            eventData.pressEventCamera,
            out position
        );

        Vector2 radius = background.sizeDelta / 2f;

        Vector2 input = new Vector2(
            position.x / radius.x,
            position.y / radius.y
        );

        input = Vector2.ClampMagnitude(input, 1f);

        handle.anchoredPosition = input * handleRange;

        if (MobileControls.Instance != null)
            MobileControls.Instance.SetMovement(input);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ResetJoystick();
    }

    private void ResetJoystick()
    {
        if (handle != null)
            handle.anchoredPosition = Vector2.zero;

        if (MobileControls.Instance != null)
            MobileControls.Instance.SetMovement(Vector2.zero);
    }
    }
