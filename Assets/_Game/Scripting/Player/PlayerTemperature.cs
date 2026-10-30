using Assets._Game.Scripting.GameManagement.SaveManager;
using UnityEngine;

public class PlayerTemperature : MonoBehaviour
{
    private LevelManager levelManager;
    private WeatherManager weatherManager;
    private TimeManager timeManager;


    /// <summary>
    /// Current player body temperature in Celsius.
    /// </summary>
    public float BodyTemperature { get; private set; } = 37f;

    /// <summary>
    /// Normalized body temperature.
    /// </summary>
    public float TemperatureNormalized =>
        Mathf.InverseLerp(minBodyTemperature, maxBodyTemperature, BodyTemperature);

    [Header("Time Settings")]

    [SerializeField]
    private float refreshTime = 0.5f;

    [Header("Temperature Settings")]

    [SerializeField]
    private float normalBodyTemperature = 37f;

    [SerializeField]
    private float minBodyTemperature = 30f;

    [SerializeField]
    private float maxBodyTemperature = 40f;

    [SerializeField]
    private float temperatureChangeRate = 5f;

    [SerializeField]
    private float indoorRecoveryRate = 5f;

    [SerializeField]
    private float comfortableAmbientTemperature = 15f;

    private float timeKeep = 0f;
    private float previousTime = 0f;
    private int previousDay = 1;

    private void Start()
    {
        levelManager = LevelManager.Instance;
        weatherManager = WeatherManager.Instance;
        timeManager = TimeManager.Instance;

        previousTime = timeManager.TimeOfDay;
        previousDay = timeManager.Day;

        LoadState();
    }

    private void Update()
    {
        timeKeep += Time.deltaTime;

        if (timeKeep < refreshTime)
            return;

        timeKeep = 0f;

        float dayTimeDelta =
            (timeManager.Day - previousDay) * 24f +
            (timeManager.TimeOfDay - previousTime);

        dayTimeDelta = Mathf.Max(0f, dayTimeDelta);

        UpdateTemperature(dayTimeDelta);

        previousTime = timeManager.TimeOfDay;
        previousDay = timeManager.Day;
    }

    private void UpdateTemperature(float dayTimeDelta)
    {
        float previousTemperature = BodyTemperature;

        if (levelManager.IsInside)
        {
            BodyTemperature = Mathf.MoveTowards(
                BodyTemperature,
                normalBodyTemperature,
                indoorRecoveryRate * dayTimeDelta
            );
        }
        else
        {
            float ambientTemperature = weatherManager.AmbientTemperature;

            float coldStrength = Mathf.InverseLerp(
                comfortableAmbientTemperature,
                -40f,
                ambientTemperature
            );

            BodyTemperature -=
                coldStrength *
                temperatureChangeRate *
                dayTimeDelta;
        }

        BodyTemperature = Mathf.Clamp(
            BodyTemperature,
            minBodyTemperature,
            maxBodyTemperature
        );

        float temperatureDelta = BodyTemperature - previousTemperature;

        Debug.Log($"Body Temp: {BodyTemperature:F3}°C | Delta: {temperatureDelta:+0.000;-0.000;0.000}°C");
    }

    private void LoadState()
    {
        BodyTemperature = Mathf.Clamp(
            SessionManager.Instance.State.BodyTemperature,
            minBodyTemperature,
            maxBodyTemperature
        );
    }

    private void SaveState()
    {
        if (SessionManager.Instance == null)
            return;

        SessionManager.Instance.State.BodyTemperature = BodyTemperature;
    }

    private void OnDestroy()
    {
        SaveState();
    }
}