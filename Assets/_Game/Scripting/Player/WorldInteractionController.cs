using SignalVoid.Model;
using UnityEngine;

public class WorldInteractionController : MonoBehaviour
{
    public bool HoveringOverInteractable { get; private set; }

    [SerializeField]
    private Transform interactionOrigin;

    [SerializeField]
    private float interactionDistance = 5f;

    [SerializeField]
    private LayerMask collisionMask;

    private RaycastHit currentHitInfo;

    void Update()
    {
        UpdateRaycast();

        if (Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }
    }

    private void Interact()
    {
        if (!HoveringOverInteractable)
            return;

        IInteractable interactable = currentHitInfo.collider.GetComponent<IInteractable>();

        interactable?.Interact();
    }

    private void UpdateRaycast()
    {
        if(!Physics.Raycast(
            interactionOrigin.position,
            interactionOrigin.forward,
            out RaycastHit hitInfoOut,
            interactionDistance,
            collisionMask,
            QueryTriggerInteraction.Collide))
        {
            HoveringOverInteractable = false;
            return;
        }

        if (hitInfoOut.collider.GetComponent<IInteractable>() == null)
        {
            HoveringOverInteractable = false;
            return;
        }

        currentHitInfo = hitInfoOut;

        HoveringOverInteractable = true;
    }
}
