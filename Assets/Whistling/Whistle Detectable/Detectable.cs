using UnityEngine;

// any gameobject with this script can be detected by the whistle mechanic.
[RequireComponent(typeof(BoxCollider2D))]
public class Detectable : MonoBehaviour, IDetectable
{

    void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    // call this method whenever a whistle detects it
    public void OnWhistleDetected(Vector3 whistleOrigin)
    {
        
    }

}
