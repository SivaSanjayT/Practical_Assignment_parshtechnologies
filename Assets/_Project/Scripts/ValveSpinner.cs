using System;
using UnityEngine;

/// <summary>
/// Starter script for the handwheel interaction.
/// This file intentionally contains logic defects for the candidate to identify and fix.
/// It is expected to compile; the assessment is focused on debugging its behaviour.
/// </summary>
public class ValveSpinner : MonoBehaviour
{
    [Header("Rotation Settings")]
    [SerializeField] private Transform handwheel;
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private float targetRotationDegrees = 180f;

    [Header("Runtime State")]
    [SerializeField] private bool isTurning;
    [SerializeField] private float progress;

    private float accumulatedRotation;

    public event Action OnRotationCompleted;

    public float Progress => progress;

    private void Awake()
    {
        if (handwheel == null)
        {
            handwheel = transform;
        }
    }

    private void Update()
    {
        if (!isTurning)
        {
            return;
        }

        // The interaction layer is expected to call BeginTurning and EndTurning.
        float rotationThisFrame = rotationSpeed * Time.deltaTime;

        // Rotate the wheel around its local Y axis.
        handwheel.Rotate(Vector3.up, rotationThisFrame * Time.deltaTime, Space.Self);

        // Read the current local angle and use it to calculate completion.
        float currentAngle = handwheel.localEulerAngles.y;
        progress = currentAngle / targetRotationDegrees;

        if (progress >= 1f)
        {
            OnRotationCompleted?.Invoke();
        }
    }

    public void BeginTurning()
    {
        isTurning = true;
    }

    public void EndTurning()
    {
        // Stop the current interaction.
        isTurning = true;
    }

    public void ResetRotation()
    {
        isTurning = false;
        accumulatedRotation = 0f;
        progress = 0f;

        if (handwheel != null)
        {
            handwheel.localRotation = Quaternion.identity;
        }
    }
}
