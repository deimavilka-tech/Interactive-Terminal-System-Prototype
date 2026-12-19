using System.Collections.Generic;
using UnityEngine;
using Mediapipe.Tasks.Components.Containers;
using Mediapipe.Tasks.Vision.HandLandmarker;
using Mediapipe.Unity.Sample.HandLandmarkDetection;

public class HandGestureRecognizer : MonoBehaviour
{
    private HandLandmarkerRunner runner;
    private readonly object resultLock = new object();
    public bool IsTrackingIndex {get; private set;}
    public bool IsClosedFist {get; private set;}
    public Vector2 IndexTipPosition {get; private set;}

    [SerializeField, Range(100f, 180f)]
    private float extendedAngle = 150f;

    [SerializeField, Range(0f, 120f)]
    private float curledAngle = 110f;

    private bool pendingTracking;
    private bool pendingClosedFist;
    private Vector2 pendingPosition;
    private bool hasPendingResult;

    private bool previousTrackingState;
    private bool previousClosedFistState;

    private void Start()
    {
        runner = GetComponent<HandLandmarkerRunner>();
        runner.OnHandResults += ProcessHandResults;
    }

    private void OnDestroy()
    {
        runner.OnHandResults -= ProcessHandResults;
    }

    private void ProcessHandResults(HandLandmarkerResult result)
    {
        bool tracking = false;
        bool closedFist = false;
        Vector2 position = Vector2.zero;

        if (result.handLandmarks != null &&
            result.handLandmarks.Count > 0)
        {
            var lm = result.handLandmarks[0].landmarks;

            if (lm.Count >= 21)
            {
                closedFist = IsClosedFistGesture(lm);
                tracking = !closedFist;

                position = new Vector2(lm[8].x, 1f - lm[8].y);
            }
        }

        lock (resultLock)
        {
            pendingTracking = tracking;
            pendingClosedFist = closedFist;
            pendingPosition = position;
            hasPendingResult = true;
        }
    }

    private void Update()
    {
        bool tracking;
        bool closedFist;
        Vector2 position;

        lock (resultLock)
        {
            if (!hasPendingResult)
                return;

            tracking = pendingTracking;
            closedFist = pendingClosedFist;
            position = pendingPosition;
            hasPendingResult = false;
        }

        IsTrackingIndex = tracking;
        IsClosedFist = closedFist;

        if (tracking) IndexTipPosition = position;

        if (tracking != previousTrackingState)
        {
            previousTrackingState = tracking;
        }

        if (closedFist != previousClosedFistState)
        {
            previousClosedFistState = closedFist;
        }
    }

    private bool IsClosedFistGesture(
        IList<NormalizedLandmark> lm)
    {
        bool indexCurled = IsFingerCurled(lm, 5, 6, 8);

        bool middleCurled = IsFingerCurled(lm, 9, 10, 12);

        bool ringCurled = IsFingerCurled(lm, 13, 14, 16);

        bool pinkyCurled = IsFingerCurled(lm, 17, 18, 20);

        return indexCurled && middleCurled && ringCurled && pinkyCurled;
    }

    private bool IsFingerCurled(IList<NormalizedLandmark> lm,int mcp, int pip, int tip)
    {
        float angle = CalculateAngle(
            lm[mcp].x, lm[mcp].y,
            lm[pip].x, lm[pip].y,
            lm[tip].x, lm[tip].y
        );

        return angle < curledAngle;
    }

    private float CalculateAngle(
        float ax, float ay,
        float bx, float by,
        float cx, float cy)
    {
        float v1x = ax - bx;
        float v1y = ay - by;

        float v2x = cx - bx;
        float v2y = cy - by;

        float dot = v1x * v2x + v1y * v2y;

        float mag1 = Mathf.Sqrt(v1x * v1x + v1y * v1y);
        float mag2 = Mathf.Sqrt(v2x * v2x + v2y * v2y);

        if (mag1 * mag2 < 0.000001f)
            return 0f;

        float cosine = Mathf.Clamp(
            dot / (mag1 * mag2), -1f, 1f
        );

        return Mathf.Acos(cosine) * Mathf.Rad2Deg;
    }
}
