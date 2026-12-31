using System;
using UnityEngine;

public class ValveSpinner : MonoBehaviour, IInteractable
{
    [Header("Rotation Settings")]
    [SerializeField] private Transform handwheel;
    [SerializeField] private Vector3 rotationAxis = Vector3.up;
    [SerializeField] private bool clockwise = true;
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private float targetRotationDegrees = 180f;

    [Header("Procedure")]
    [SerializeField] private ProcedureController procedure;

    [Header("Runtime State")]
    [SerializeField] private bool isTurning;
    [SerializeField] private float progress;

    private float accumulatedRotation;
    private bool isComplete;
    private Quaternion originalLocalRotation;

    public event Action OnRotationCompleted;

    public string ActionName
    {
        get { return "rotate_valve"; }
    }

    public float Progress
    {
        get { return progress; }
    }

    private void Awake()
    {
        if (handwheel == null)
        {
            handwheel = transform;
        }

        targetRotationDegrees = Mathf.Max(1f, targetRotationDegrees);
        originalLocalRotation = handwheel.localRotation;
    }

    private void Update()
    {
        if (!isTurning || isComplete)
        {
            return;
        }

        float remaining = targetRotationDegrees - accumulatedRotation;
        accumulatedRotation += Mathf.Min(rotationSpeed * Time.deltaTime, remaining);
        progress = Mathf.Clamp01(accumulatedRotation / targetRotationDegrees);

        float angle = clockwise ? accumulatedRotation : -accumulatedRotation;
        handwheel.localRotation = originalLocalRotation * Quaternion.AngleAxis(angle, rotationAxis);

        if (progress < 1f)
        {
            return;
        }

        isTurning = false;
        isComplete = true;

        OnRotationCompleted?.Invoke();

        if (procedure != null)
        {
            procedure.CompleteStep(ActionName);
        }
    }

    public void Configure(Vector3 axis, bool turnClockwise, float degrees)
    {
        rotationAxis = axis.normalized;
        clockwise = turnClockwise;
        targetRotationDegrees = Mathf.Max(1f, degrees);
    }

    public void BeginTurning()
    {
        if (isComplete)
        {
            return;
        }

        isTurning = true;
    }

    public void EndTurning()
    {
        isTurning = false;
    }

    public void ResetRotation()
    {
        isTurning = false;
        isComplete = false;
        accumulatedRotation = 0f;
        progress = 0f;

        if (handwheel != null)
        {
            handwheel.localRotation = originalLocalRotation;
        }
    }

    public void OnInteractionStarted(RaycastHit hit)
    {
        if (procedure != null && !procedure.RequestAction(ActionName))
        {
            return;
        }

        BeginTurning();
    }

    public void OnInteractionHeld(Ray pointerRay)
    {
    }

    public void OnInteractionEnded()
    {
        EndTurning();
    }
}
