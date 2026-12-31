using UnityEngine;

public class WorkpieceInteraction : MonoBehaviour, IInteractable
{
    [SerializeField] private ProcedureController procedure;
    [SerializeField] private Transform clampSnapPoint;
    [SerializeField] private float snapDistance = 0.22f;
    [SerializeField] private float returnDuration = 0.3f;

    private Vector3 startPosition;
    private Quaternion startRotation;

    private bool isDragging;
    private bool isPlaced;
    private bool isReturning;
    private float grabDistance;
    private Vector3 grabOffset;
    private float returnTimer;
    private Vector3 returnFromPosition;

    public string ActionName
    {
        get { return "position_workpiece"; }
    }

    private void Awake()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    public void OnInteractionStarted(RaycastHit hit)
    {
        if (isDragging || isReturning)
        {
            return;
        }

        if (procedure != null && !procedure.RequestAction(ActionName))
        {
            return;
        }

        if (isPlaced)
        {
            return;
        }

        isDragging = true;
        grabDistance = hit.distance;
        grabOffset = transform.position - hit.point;
    }

    public void OnInteractionHeld(Ray pointerRay)
    {
        if (!isDragging)
        {
            return;
        }

        transform.position = pointerRay.GetPoint(grabDistance) + grabOffset;
    }

    public void OnInteractionEnded()
    {
        if (!isDragging)
        {
            return;
        }

        isDragging = false;

        if (clampSnapPoint != null && Vector3.Distance(transform.position, clampSnapPoint.position) <= snapDistance)
        {
            PlaceInClamp();
            return;
        }

        returnFromPosition = transform.position;
        returnTimer = 0f;
        isReturning = true;

        if (procedure != null)
        {
            procedure.ShowWarning("Place the workpiece inside the clamp.");
        }
    }

    public void ResetState()
    {
        isDragging = false;
        isPlaced = false;
        isReturning = false;
        returnTimer = 0f;

        transform.position = startPosition;
        transform.rotation = startRotation;
    }

    private void PlaceInClamp()
    {
        transform.position = clampSnapPoint.position;
        transform.rotation = clampSnapPoint.rotation;
        isPlaced = true;

        if (procedure != null)
        {
            procedure.CompleteStep(ActionName);
        }
    }

    private void Update()
    {
        if (!isReturning)
        {
            return;
        }

        returnTimer += Time.deltaTime;
        float t = Mathf.Clamp01(returnTimer / returnDuration);
        transform.position = Vector3.Lerp(returnFromPosition, startPosition, Mathf.SmoothStep(0f, 1f, t));

        if (t < 1f)
        {
            return;
        }

        isReturning = false;
        transform.rotation = startRotation;
    }
}
