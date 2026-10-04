using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


//class allows you to handle interactions
//one of its purposes will be to handle whenever the player is standing on top of 2 interactable objects
public class UseInteractables : MonoBehaviour
{
    public InteractionNotifierSO interactionNotifierSO;
    public List<IInteractable> interactablesTouched = new List<IInteractable>();

    [Tooltip("Used for debugging purposes. Shows me what gameobjects have come into interact range.")]
    public List<GameObject> interactableGameObjectsTouched = new List<GameObject>();

    void OnTriggerEnter(Collider collision)
    {
        IInteractable interactable = collision.GetComponent<IInteractable>();
        if (interactable != null && !interactablesTouched.Contains(interactable))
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

            interactablesTouched.Add(collision.GetComponent<IInteractable>());
            interactableGameObjectsTouched.Add(collision.gameObject);
            //Debug.Log("interacted with " + collision.gameObject.name);
        }
    }

    void OnTriggerExit(Collider collision)
    {
        IInteractable interactable = collision.GetComponent<IInteractable>();
        if (interactable != null)
        {
            interactablesTouched.Remove(interactable);
            interactableGameObjectsTouched.Remove(collision.gameObject);
        }
    }

    // uses the latest touched interactable
    public void UseInteraction()
    {
        if (interactablesTouched.Count == 0)
        {
            Debug.Log("There was nothing to interact with.");
            return;
        }

        Debug.Log("Interacting with " + interactableGameObjectsTouched[interactableGameObjectsTouched.Count - 1].name);
        // interactablesTouched[interactablesTouched.Count - 1].Interact();
        // there is currently an issue where the game object can be set to inactive
        // which then prevents sound from being played at all.
        // also, it gets removed from the list immediately after being interacted with
        // so it cant play sound that way either.   
        if(interactablesTouched[interactablesTouched.Count - 1].Interact())
        {
            // if an interaction sfx exist and the player succesfully interacts, play it.
            // interaction sound effcets will be child objects in their interactable object
            Debug.Log("interact game object exists? " + interactableGameObjectsTouched[interactableGameObjectsTouched.Count - 1] != null);     
        }

        Debug.Log("used interaction");
        interactablesTouched.RemoveAt(interactablesTouched.Count - 1);
        interactableGameObjectsTouched.RemoveAt(interactableGameObjectsTouched.Count - 1);
    }

    public void FireUseInteraction(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            UseInteraction();
        }
    }

    public void ClearInteractablesTouched()
    {
        interactablesTouched.Clear();
    }


}
