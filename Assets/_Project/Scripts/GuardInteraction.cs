using UnityEngine;

public class GuardInteraction : MonoBehaviour, IInteractable
{
    [SerializeField] private ProcedureController procedure;
    [SerializeField] private float openLocalPositionX = -0.664f;
    [SerializeField] private float closedLocalPositionX = 0.186f;
    [SerializeField] private float closeDuration = 1.2f;

    private bool isMoving;
    private bool isClosed;
    private float moveTimer;

    public string ActionName
    {
        get { return "close_guard"; }
    }

    public void OnInteractionStarted(RaycastHit hit)
    {
        if (isMoving)
        {
            return;
        }

        if (procedure != null && !procedure.RequestAction(ActionName))
        {
            return;
        }

        if (isClosed)
        {
            return;
        }

        moveTimer = 0f;
        isMoving = true;
    }

    public void OnInteractionHeld(Ray pointerRay)
    {
    }

    public void OnInteractionEnded()
    {
    }

    public void ResetState()
    {
        isMoving = false;
        isClosed = false;
        moveTimer = 0f;

        SetLocalPositionX(openLocalPositionX);
    }

    private void Update()
    {
        if (!isMoving)
        {
            return;
        }

        moveTimer += Time.deltaTime;
        float t = Mathf.Clamp01(moveTimer / closeDuration);

        SetLocalPositionX(Mathf.Lerp(openLocalPositionX, closedLocalPositionX, Mathf.SmoothStep(0f, 1f, t)));

        if (t < 1f)
        {
            return;
        }

        isMoving = false;
        isClosed = true;

        if (procedure != null)
        {
            procedure.CompleteStep(ActionName);
        }
    }

    private void SetLocalPositionX(float x)
    {
        Vector3 position = transform.localPosition;
        position.x = x;
        transform.localPosition = position;
    }
}
