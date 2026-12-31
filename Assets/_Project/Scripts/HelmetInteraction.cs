using UnityEngine;

public class HelmetInteraction : MonoBehaviour, IInteractable
{
    [SerializeField] private ProcedureController procedure;
    [SerializeField] private Transform equippedAnchor;
    [SerializeField] private float equipDuration = 0.35f;

    private Vector3 startPosition;
    private Quaternion startRotation;
    private Transform startParent;

    private Vector3 moveFromPosition;
    private Quaternion moveFromRotation;
    private float moveTimer;
    private bool isMoving;
    private bool isEquipped;

    public string ActionName
    {
        get { return "wear_helmet"; }
    }

    private void Awake()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
        startParent = transform.parent;
    }

    public void OnInteractionStarted(RaycastHit hit)
    {
        if (isMoving || equippedAnchor == null)
        {
            return;
        }

        if (procedure != null && !procedure.RequestAction(ActionName))
        {
            return;
        }

        if (isEquipped)
        {
            return;
        }

        moveFromPosition = transform.position;
        moveFromRotation = transform.rotation;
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
        isEquipped = false;
        moveTimer = 0f;

        transform.SetParent(startParent, false);
        transform.position = startPosition;
        transform.rotation = startRotation;
        transform.localScale = Vector3.one;
    }

    private void Update()
    {
        if (!isMoving)
        {
            return;
        }

        moveTimer += Time.deltaTime;
        float t = Mathf.Clamp01(moveTimer / equipDuration);
        float smooth = Mathf.SmoothStep(0f, 1f, t);

        transform.position = Vector3.Lerp(moveFromPosition, equippedAnchor.position, smooth);
        transform.rotation = Quaternion.Slerp(moveFromRotation, equippedAnchor.rotation, smooth);

        if (t < 1f)
        {
            return;
        }

        isMoving = false;
        isEquipped = true;

        transform.SetParent(equippedAnchor, true);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        if (procedure != null)
        {
            procedure.CompleteStep(ActionName);
        }
    }
}
