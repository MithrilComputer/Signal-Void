using UnityEngine;

public class PlayerTemperature : MonoBehaviour
{
    private LevelManager levelManager;
    private WeatherManager weatherManager;
    private TimeManager timeManager;

    /// <summary>
    /// Current player body temperature in Celsius
    /// </summary>
    public float BodyTemperature { get; private set; } = 37f;

    /// <summary>
    /// Normalized body temperature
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
    private float temperatureChangeRate = 0.5f;

    [SerializeField]
    private float indoorRecoveryRate = 1f;


    private float timeKeep = 0f;


    private void Start()
    {
        levelManager = LevelManager.Instance;
        weatherManager = WeatherManager.Instance;
        timeManager = TimeManager.Instance;
    }

    private void Update()
    {
        timeKeep += Time.deltaTime;

        if (timeKeep < refreshTime)
            return;

        timeKeep = 0f;

        UpdateTemperature();

        Debug.Log($"Body Temperature: {BodyTemperature}");
    }

    private void UpdateTemperature()
    {
        if (levelManager.IsInside)
        {
            BodyTemperature = Mathf.MoveTowards(
                BodyTemperature,
                normalBodyTemperature,
                indoorRecoveryRate * refreshTime
            );

            return;
        }

        float ambientTemperature = weatherManager.AmbientTemperature;

        if (ambientTemperature < normalBodyTemperature)
        {
            float coldStrength = Mathf.InverseLerp(
                normalBodyTemperature,
                -40f,
                ambientTemperature
            );

            BodyTemperature -= coldStrength * temperatureChangeRate * refreshTime;
        }

        BodyTemperature = Mathf.Clamp(
            BodyTemperature,
            minBodyTemperature,
            maxBodyTemperature
        );
    }
}