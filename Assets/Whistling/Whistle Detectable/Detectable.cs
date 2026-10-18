using UnityEngine;

// any gameobject with this script can be detected by the whistle mechanic.
public class Detectable : MonoBehaviour, IDetectable
{
    // call this method whenever a whistle detects it
    public void OnWhistleDetected(Vector3 whistleOrigin)
    {
        
    }

}
