using SignalVoid.Model;
using UnityEngine;

public class WorldInteractionController : MonoBehaviour
{
    [SerializeField]
    private Transform interactionOrigin;

    [SerializeField]
    private float interactionDistance = 5f;

    [SerializeField]
    private LayerMask collisionMask;

    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            Interact();
        }
    }

    private void Interact()
    {
        if (!Physics.Raycast(
            interactionOrigin.position,
            interactionOrigin.forward,
            out RaycastHit hitInfo,
            interactionDistance,
            collisionMask, 
            QueryTriggerInteraction.Collide))
        {
            return;
        }

        IInteractable interactable = hitInfo.collider.GetComponent<IInteractable>();

        interactable?.Interact();
    }
}
