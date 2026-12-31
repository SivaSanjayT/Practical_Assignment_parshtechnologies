using UnityEngine;
using UnityEngine.InputSystem;

public class OrbitCamera : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private Transform orbitTarget;
    [SerializeField] private PlayerInputController pointerInput;

    [Header("Orbit")]
    [SerializeField] private float orbitSensitivity = 0.16f;
    [SerializeField] private float minPitch = -5f;
    [SerializeField] private float maxPitch = 65f;

    [Header("Zoom")]
    [SerializeField] private float zoomSpeed = 0.02f;
    [SerializeField] private float minDistance = 2.5f;
    [SerializeField] private float maxDistance = 8f;

    private InputAction orbitAction;
    private InputAction lookAction;
    private InputAction zoomAction;
    private float yaw;
    private float pitch;
    private float distance;

    private void Awake()
    {
        if (orbitTarget != null)
        {
            distance = Vector3.Dot(orbitTarget.position - transform.position, transform.forward);
        }

        yaw = Mathf.Repeat(transform.eulerAngles.y, 360f);
        pitch = Mathf.Clamp(NormalizeAngle(transform.eulerAngles.x), minPitch, maxPitch);

        BindActions();
    }

    private void OnEnable()
    {
        EnableActions(true);
    }

    private void OnDisable()
    {
        EnableActions(false);
    }

    private void Update()
    {
        if (orbitTarget == null)
        {
            return;
        }

        if (pointerInput != null && pointerInput.IsInteracting)
        {
            return;
        }

        bool changed = false;

        if (orbitAction != null && orbitAction.IsPressed() && lookAction != null)
        {
            Vector2 delta = lookAction.ReadValue<Vector2>();
            yaw += delta.x * orbitSensitivity;
            pitch = Mathf.Clamp(pitch - delta.y * orbitSensitivity, minPitch, maxPitch);
            changed = true;
        }

        if (zoomAction != null)
        {
            float scroll = zoomAction.ReadValue<float>();
            if (Mathf.Abs(scroll) > 0.01f)
            {
                distance = Mathf.Clamp(distance - scroll * zoomSpeed, minDistance, maxDistance);
                changed = true;
            }
        }

        if (changed)
        {
            ApplyOrbit();
        }
    }

    private void BindActions()
    {
        if (inputActions == null)
        {
            return;
        }

        InputActionMap map = inputActions.FindActionMap("Workshop", false);
        if (map == null)
        {
            return;
        }

        orbitAction = map.FindAction("Orbit", false);
        lookAction = map.FindAction("PointerDelta", false);
        zoomAction = map.FindAction("Zoom", false);
    }

    private void EnableActions(bool enable)
    {
        if (orbitAction != null)
        {
            orbitAction.Enable();
        }

        if (lookAction != null)
        {
            lookAction.Enable();
        }

        if (zoomAction != null)
        {
            zoomAction.Enable();
        }
    }

    private void ApplyOrbit()
    {
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        transform.rotation = rotation;
        transform.position = orbitTarget.position - rotation * Vector3.forward * distance;
    }

    private static float NormalizeAngle(float angle)
    {
        return angle > 180f ? angle - 360f : angle;
    }
}
