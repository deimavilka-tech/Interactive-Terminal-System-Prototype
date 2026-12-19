
using UnityEngine;

public class HandCursorController : MonoBehaviour
{
    public HandGestureRecognizer handRecognizer;
    public RectTransform cursor;

    public float smoothTime = 0.06f;
    public bool mirrorHorizontal = false;

    private Vector2 currentVelocity;
    private bool hasStartedTracking;

    private RectTransform cursorParent;

    private void Start()
    {
        cursorParent = cursor.parent as RectTransform;
        cursor.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!handRecognizer.IsTrackingIndex)
            return;

        Vector2 fingerPosition = handRecognizer.IndexTipPosition;

        float x = fingerPosition.x;

        if (mirrorHorizontal)
            x = 1f - x;

        Vector2 screenPosition = new Vector2(
            x * Screen.width,
            fingerPosition.y * Screen.height
        );

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(cursorParent, screenPosition, null, out Vector2 localPosition))
        {
            return;
        }

        if (!hasStartedTracking)
        {
            cursor.gameObject.SetActive(true);
            cursor.anchoredPosition = localPosition;

            hasStartedTracking = true;
            currentVelocity = Vector2.zero;

            return;
        }

        cursor.anchoredPosition = Vector2.SmoothDamp(
            cursor.anchoredPosition,
            localPosition,
            ref currentVelocity,
            smoothTime
        );
    }
}
