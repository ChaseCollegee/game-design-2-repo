using UnityEngine;

public class PurificationManager : MonoBehaviour
{
    [SerializeField] int purificationBase = 0;
    public int purificationLevel = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        purificationLevel = purificationBase;
    }

    // Update is called once per frame
    void Update()
    {
        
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
