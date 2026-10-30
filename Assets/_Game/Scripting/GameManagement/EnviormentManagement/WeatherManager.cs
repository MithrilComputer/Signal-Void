using UnityEngine;

public class WeatherManager : MonoBehaviour
{
    public static WeatherManager Instance { get; private set; }

    private TimeManager timeManager;

    public float AmbientTemperature { get; private set; } = -5.5f;

    public Vector3 WindVector { get; private set; } = Vector3.zero;

    public float WindSpeed { get; private set; } = 0f;


    [Header("Wind Settings")]

    [SerializeField]
    private float windChangeRate = 1f;

    [SerializeField]
    private float windMaxSpeed = 20f;


    [Header("Temperature Settings")]

    [SerializeField]
    private float minTemperature = -40f;

    [SerializeField]
    private float maxTemperature = -10f;


    private float timeAccumulator = 0f;

    private float seed;

    private float weatherHarshness;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        seed = Random.Range(0f, 100000f);

        timeManager = TimeManager.Instance;
    }

    private void Update()
    {
        timeAccumulator += Time.deltaTime;

        weatherHarshness =
            (Mathf.Cos(timeManager.NormalizedTimeOfDay * Mathf.PI * 2f) + 1f) / 2f;

        weatherHarshness *= Mathf.PerlinNoise(
            timeAccumulator * 0.01f,
            GetOffsetSeed(1f)
        );

        UpdateWind();
        UpdateTemperature();
    }

    private void UpdateWind()
    {
        float windChaos = windChangeRate * timeAccumulator;

        float speedX =
            Mathf.PerlinNoise(windChaos, GetOffsetSeed(10f)) * 2f - 1f;

        float speedZ =
            Mathf.PerlinNoise(windChaos, GetOffsetSeed(1000f)) * 2f - 1f;

        WindVector = new Vector3(speedX, 0f, speedZ);

        WindVector *=
            Mathf.PerlinNoise(windChaos, GetOffsetSeed(20f))
            * weatherHarshness
            * windMaxSpeed;

        WindVector = Vector3.ClampMagnitude(
            WindVector,
            windMaxSpeed
        );

        WindSpeed = WindVector.magnitude;
    }

    private void UpdateTemperature()
    {
        float noise = Mathf.PerlinNoise(
            timeAccumulator * 0.01f,
            GetOffsetSeed(30f)
        );

        float temperatureHarshness =
            Mathf.Clamp01(weatherHarshness * 1.5f + noise * 0.25f);

        AmbientTemperature = Mathf.Lerp(
            maxTemperature,
            minTemperature,
            temperatureHarshness
        );
    }

    private float GetOffsetSeed(float offset)
    {
        return seed + offset;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}