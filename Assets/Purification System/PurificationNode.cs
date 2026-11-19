using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class PurificationNode : MonoBehaviour, IInteractable
{
    //Reference to global object, feel free to change
    [SerializeField] private PurificationManager purificationScript;
    [SerializeField] private int purificationAdded = 0;

    [Header("Interaction to add")]
    public InteractionData interationData;

    private bool purified = false;

    void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    //Adds to global purification level, check if purified already before using this
    void increasePurification()
    {
        purificationScript.updatePurification(purificationAdded);
    }

    public bool Interact()
    {
        if (!purified)
        {
            purified = true;
            increasePurification();
            return true;
        }
        return false;
    }
}