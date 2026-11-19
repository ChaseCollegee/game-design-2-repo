using UnityEngine;

public class PlayerCheckpoint : MonoBehaviour
{
    public Vector3 Position { get; private set; }
    public bool HasCheckpoint { get; private set; } = false;

    public void SetCheckpoint()
    {
        Position = transform.position;
        HasCheckpoint = true;
    }

    public void ClearCheckpoint()
    {
        HasCheckpoint = false;
    }
}