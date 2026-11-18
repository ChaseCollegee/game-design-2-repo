using UnityEngine;

public class PurificationManager : MonoBehaviour
{
    public static PurificationManager instance;
    [SerializeField] int purificationBase = 0;
    public int purificationLevel = 0;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        purificationLevel = purificationBase;
    }

    public void updatePurification(int addedPurification)
    {
        purificationLevel += addedPurification;
    }

    public int getPurification()
    {
        return purificationLevel;
    }
}
