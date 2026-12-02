using UnityEngine;

public class InteractionNotifier : MonoBehaviour
{

    public GameObject itemNotification;
    public GameObject currentlyInteractingWithObject;
    public InteractionNotifierSO interactionNotifierSO;

    void OnEnable()
    {
        interactionNotifierSO.onDisableInteractNotification += DisableInteractNotification;
    }

    void OnDisable()
    {
        interactionNotifierSO.onDisableInteractNotification -= DisableInteractNotification;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        IInteractable interactable = other.GetComponent<IInteractable>();
        if (interactable != null)
        {
            // if the IInteractable is null, don't add it to the list
            if (interactable is MonoBehaviour mb)
            {
                if (!mb.enabled)
                {
                    Debug.Log("interactable is disabled");
                    return;
                }
            }


            // dont enable notification for interactables that you dont meet the requirements for
            // if this script doesnt work its probably because of this
            InteractionRequirementBase interactionReq = other.GetComponent<InteractionRequirementBase>();
            if (interactionReq != null)
            {
                if (!interactionReq.MetRequirements()) return;
            }

            currentlyInteractingWithObject = other.gameObject;
            //SpriteRenderer interactSprite = other.GetComponent<SpriteRenderer>();
            //itemNotification.transform.position = other.transform.position;
            if (itemNotification == null) return;
            itemNotification.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<IInteractable>() != null)
        {
            DisableInteractNotification();
        }
    }

    public void DisableInteractNotification()
    {
        itemNotification.SetActive(false);
        //itemNotification.transform.position = new Vector3(0, 0, 0);
        currentlyInteractingWithObject = null;
    }

    // public void EnableInteractionNotificationIfNotEmpty()
    // {
    //     if (currentlyINteracting)
    // }


}
