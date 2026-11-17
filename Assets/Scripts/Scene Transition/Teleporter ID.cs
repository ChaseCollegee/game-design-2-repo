using UnityEngine;

[CreateAssetMenu(fileName = "TeleporterID", menuName = "TeleporterID", order = 1)]
public class TeleporterID : ScriptableObject
{
    public string desiredScene;
    public Vector3 desiredPosition;
}
