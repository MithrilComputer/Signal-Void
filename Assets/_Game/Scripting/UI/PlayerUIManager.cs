using UnityEngine;
using UnityEngine.UI;

public class PlayerUIManager : MonoBehaviour
{
    [Header("Menu References")]

    [SerializeField]
    private GameObject objectivesMenuObject;

    [Header("Sprites")]

    [SerializeField]
    private Image interactIcon;


    [Header("Sliders")]

    [SerializeField]
    private Slider healthBarSlider;

    [SerializeField]
    private Slider hungerBarSlider;

    [SerializeField]
    private Slider thirstBarSlider;

    [SerializeField]
    private Slider temperatureSlider;


    private GameObject playerInstance;

    private PlayerNeeds playerNeeds;

    private PlayerTemperature playerTemperature;

    private PlayerHealth playerHealth;

    private WorldInteractionController playerInteractionController;


    private float timeKeep = 0f;

    private bool updateReference = true;

    private void Start()
    {
        UpdatePlayerReferences();
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.G))
        {
            objectivesMenuObject.SetActive(!objectivesMenuObject.activeSelf);
        }

        if (updateReference)
        {
            UpdatePlayerReferences();
        }

        if (playerInstance == null)
        {
            updateReference = true;
            timeKeep = 0f;
            return;
        }

        UpdateInteractIcon();

        UpdateSliders();
    }

    private void UpdatePlayerReferences()
    {
        playerInstance = PlayerSpawner.PlayerInstance;

        if (playerInstance == null)
            return;

        playerNeeds = playerInstance.GetComponent<PlayerNeeds>();
        playerTemperature = playerInstance.GetComponent<PlayerTemperature>();
        playerHealth = playerInstance.GetComponent<PlayerHealth>();
        playerInteractionController = playerInstance.GetComponent<WorldInteractionController>();

        updateReference = false;
    }

    private void UpdateInteractIcon()
    {
        if (playerInteractionController.HoveringOverInteractable)
        {
            interactIcon.enabled = true;
        }
        else
        {
            interactIcon.enabled = false;
        }
    }

    private void UpdateSliders()
    {
        healthBarSlider.value = playerHealth.HealthNormalized;
        hungerBarSlider.value = playerNeeds.CaloriesNormalized;
        thirstBarSlider.value = playerNeeds.ThirstNormalized;
        temperatureSlider.value = playerTemperature.TemperatureNormalized;
    }
}
