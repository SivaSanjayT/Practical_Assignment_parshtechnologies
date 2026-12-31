using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private Camera sceneCamera;
    [SerializeField] private LayerMask interactionMask = ~0;
    [SerializeField] private float maxRayDistance = 12f;

    private InputAction pointerPositionAction;
    private InputAction interactAction;
    private IInteractable activeInteractable;

    public bool IsInteracting
    {
        get { return activeInteractable != null; }
    }

    private void Awake()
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

        pointerPositionAction = map.FindAction("PointerPosition", false);
        interactAction = map.FindAction("Interact", false);
    }

    private void OnEnable()
    {
        if (pointerPositionAction != null)
        {
            pointerPositionAction.Enable();
        }

        if (interactAction != null)
        {
            interactAction.Enable();
        }
    }

    private void OnDisable()
    {
        if (pointerPositionAction != null)
        {
            pointerPositionAction.Disable();
        }

        if (interactAction != null)
        {
            interactAction.Disable();
        }
    }

    private void Update()
    {
        if (interactAction == null || sceneCamera == null)
        {
            return;
        }

        if (activeInteractable == null)
        {
            if (interactAction.WasPressedThisFrame() && !IsPointerOverUI())
            {
                StartInteraction();
            }

            return;
        }

        if (interactAction.WasReleasedThisFrame() || !interactAction.IsPressed())
        {
            EndInteraction();
            return;
        }

        activeInteractable.OnInteractionHeld(GetPointerRay());
    }

    public void CancelInteraction()
    {
        EndInteraction();
    }

    private void StartInteraction()
    {
        Ray ray = GetPointerRay();
        RaycastHit hit;

        if (!Physics.Raycast(ray, out hit, maxRayDistance, interactionMask, QueryTriggerInteraction.Ignore))
        {
            return;
        }

        IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();
        if (interactable == null)
        {
            return;
        }

        activeInteractable = interactable;
        activeInteractable.OnInteractionStarted(hit);
    }

    private void EndInteraction()
    {
        if (activeInteractable == null)
        {
            return;
        }

        IInteractable finished = activeInteractable;
        activeInteractable = null;
        finished.OnInteractionEnded();
    }

    private Ray GetPointerRay()
    {
        Vector2 pointerPosition = pointerPositionAction != null ? pointerPositionAction.ReadValue<Vector2>() : Vector2.zero;
        return sceneCamera.ScreenPointToRay(pointerPosition);
    }

    private bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}
