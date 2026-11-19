using UnityEngine;

public class MainMenuCleanup : MonoBehaviour
{
    void Awake()
    {
        PersistentRoot.DestroyIfExists(); // player and UI don't come into the menu
    }
}