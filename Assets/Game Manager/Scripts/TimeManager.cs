using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }

    [Header("Time Settings")]
    [Tooltip("Time in seconds for a full day")]
    public float dayDuration = 150f;

    public float curTime = 0f;
    public float dayProgress = 0f;
    public bool paused = false;

    [Header("Level Settings")]
    public bool persistAcrossLevels = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (persistAcrossLevels)
        {
            //Save this!
            DontDestroyOnLoad(gameObject);
        }
    }

    private void Update()
    {
        if (!paused) {
            if (curTime > dayDuration) curTime = 0f;
            curTime += Time.deltaTime;
            //Right now this can be > 1
            dayProgress = curTime / dayDuration;
        }
    }

    public float getTime()
    {
        return curTime;
    }

    public float getDayProgress()
    {
        return dayProgress;
    }
}