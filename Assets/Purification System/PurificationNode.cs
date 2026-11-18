using UnityEngine;

public class PurificationNode : MonoBehaviour
{
    //Reference to global object, feel free to change
    [SerializeField] private PurificationManager purificationScript;
    [SerializeField] private int purificationAdded = 0;

    private bool purified = false;

    void Start()
    {

    }

    void Update()
    {

    }

    //Adds to global purification level, check if purified already before using this
    void increasePurification()
    {
        purificationScript.updatePurification(purificationAdded);
    }
}