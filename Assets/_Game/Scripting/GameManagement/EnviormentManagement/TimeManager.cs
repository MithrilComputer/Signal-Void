using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }

    [SerializeField]
    private float startHour = 8f;

    [SerializeField]
    [Tooltip("How many real world mins pass per in game day.")]
    private float dayLengthMins = 10f;

    /// <summary>
    /// Time of the current day in hours. 0-24
    /// </summary>
    public float TimeOfDay { get; private set; }

    /// <summary>
    /// The current day number.
    /// </summary>
    public int Day { get; private set; } = 1;

    public float NormalizedTimeOfDay => TimeOfDay / 24f;

    public bool IsPaused { get; private set; } = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        TimeOfDay = startHour;
    }

    private void Update()
    {
        if (IsPaused) return;
        
        TimeOfDay += 24f / Mathf.Max(dayLengthMins * 60f, 0.0001f) * Time.deltaTime;

        if (TimeOfDay >= 24f)
        {
            TimeOfDay -= 24f;
            Day++;
        }
    }

    public void PauseTime()
    {
        IsPaused = true;
    }

    public void ResumeTime()
    {
        IsPaused = false;
    }
}
