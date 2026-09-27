using UnityEngine;
using UnityEngine.UIElements;

public class MenuManager : MonoBehaviour
{
    /// <summary>
    /// The player instance should be assigned when the player spawns.
    /// </summary>
    public GameObject playerInstance;


    [SerializeField]
    private Slider healthSlider;

    [SerializeField]
    private Slider hungerSlider;

    [SerializeField]
    private Slider waterSlider;

    [SerializeField]
    private Slider tempratureSlider;


    private bool initialized = false;


    private PlayerHealth playerHealth;

    private PlayerNeeds playerNeeds;

    private void Update()
    {
        if (playerInstance == null)
            return;

        if (!initialized)
            Initialize();

        float healthNomralized = playerHealth.HealthNormalized;

        float hungerNormalized = playerNeeds.CaloriesNormalized;

        float thirstNormalized = playerNeeds.ThirstNormalized;


    }

    private void Initialize()
    {
        if (playerInstance == null)
            return;

        playerHealth = playerInstance.GetComponent<PlayerHealth>();

        playerNeeds = playerInstance.GetComponent<PlayerNeeds>();

        initialized = true;
    }
}
