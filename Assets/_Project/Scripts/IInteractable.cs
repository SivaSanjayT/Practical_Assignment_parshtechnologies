using UnityEngine;

public interface IInteractable
{
    string ActionName { get; }

    void OnInteractionStarted(RaycastHit hit);

    void OnInteractionHeld(Ray pointerRay);

    void OnInteractionEnded();
}
