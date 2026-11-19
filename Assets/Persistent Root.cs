using UnityEngine;

public class PersistentRoot : MonoBehaviour
{
    public static PersistentRoot Instance { get; private set; }

    void Awake()
    {
        // A copy already survived from an earlier level: remove this level's copy
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public static void DestroyIfExists()
    {
        if (Instance != null) Destroy(Instance.gameObject);
    }
}