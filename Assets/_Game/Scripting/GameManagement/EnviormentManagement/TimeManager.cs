using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }

    private float dayEndAngle = 184f;
    private float dayStartAngle = -1.2f;

    private bool worldHasSun = true;


    private float defaultEnviormentIntense = 1.4f;
    private float defaultReflectIntense = 0.5f;
    private float defaultSunIntense = 2f;

    private GameObject sunObject;
    private Light sunLight;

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

        TimeOfDay = startHour;

        SceneManager.sceneLoaded += OnSceneLoad;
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

        if(worldHasSun)
        {
            float sunAngle = NormalizedTimeOfDay * 360f - 90f;

            if(sunAngle > dayEndAngle || sunAngle < dayStartAngle)
            {
                RenderSettings.ambientIntensity = 0.05f;
                RenderSettings.reflectionIntensity = 0.1f;
                sunLight.intensity = 0f;
            } 
            else
            {
                RenderSettings.ambientIntensity = defaultEnviormentIntense;
                RenderSettings.reflectionIntensity = defaultReflectIntense;
                sunLight.intensity = defaultSunIntense;
            }

            sunObject.transform.rotation =
                Quaternion.Euler(sunAngle, 0f, 0f);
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

    private void OnSceneLoad(Scene arg0, LoadSceneMode arg1)
    {
        sunObject = GameObject.Find("Sun");

        if(sunObject == null)
        {
            worldHasSun = false;
            return;
        }

        sunLight = sunObject.GetComponent<Light>();

        worldHasSun = true;
    }
}
