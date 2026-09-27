using UnityEngine;
using UnityEngine.UI;

public class PlayerUIManager : MonoBehaviour
{
    private GameObject playerInstance;

    private PlayerNeeds playerNeeds;

    private PlayerTemperature playerTemperature;

    private PlayerHealth playerHealth;


    [SerializeField]
    private Slider healthBarSlider;

    [SerializeField]
    private Slider hungerBarSlider;

    [SerializeField]
    private Slider thirstBarSlider;

    [SerializeField]
    private Slider temperatureSlider;


    private float timeKeep = 0f;

    private bool updateReference = true;

    // Update is called once per frame
    void Update()
    {
        if (updateReference)
        {
            UpdatePlayerReferences();
        }

        if(playerInstance == null)
        {
            updateReference = true;
            timeKeep = 0f;
            return;
        }

        timeKeep += Time.deltaTime;

        if(timeKeep >= 1f)
        {
            UpdateUI();
            timeKeep = 0f;
        }
    }

    private void UpdatePlayerReferences()
    {
        playerInstance = PlayerSpawner.PlayerInstance;

        if (playerInstance == null)
            return;

        playerNeeds = playerInstance.GetComponent<PlayerNeeds>();
        playerTemperature = playerInstance.GetComponent<PlayerTemperature>();
        playerHealth = playerInstance.GetComponent<PlayerHealth>();

        updateReference = false;
    }

    private void UpdateUI()
    {
        healthBarSlider.value = playerHealth.HealthNormalized;
        hungerBarSlider.value = playerNeeds.CaloriesNormalized;
        thirstBarSlider.value = playerNeeds.ThirstNormalized;
        temperatureSlider.value = playerTemperature.TemperatureNormalized;
    }
}
