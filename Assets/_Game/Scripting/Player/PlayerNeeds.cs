using UnityEngine;

public class PlayerNeeds : MonoBehaviour
{
    [SerializeField]
    private PlayerMovementController movementController;

    private TimeManager timeManager = TimeManager.Instance;

    /// <summary>
    /// Normalized 0-1 hunger level
    /// </summary>
    public float CaloriesNormalized => Calories / maxCalories;

    /// <summary>
    /// Hunger level in kcals
    /// </summary>
    public float Calories { get; private set; } = 2200f;

    /// <summary>
    /// Normalized 0-1 thirst level
    /// </summary>
    public float ThirstNormalized => ThirstLevel / maxThirst;

    /// <summary>
    /// Thirst level in mls
    /// </summary>
    public float ThirstLevel { get; private set; } = 2600f;


    [Header("Time Settings")]

    [SerializeField]
    private float refreshTime = 0.5f;

    [Header("Hunger Settings")]

    [SerializeField]
    private float maxCalories = 3000f;

    [SerializeField]
    private float restCaloriesDraw = 100f;

    [SerializeField]
    private float walkingCaloriesDraw = 250f;

    [SerializeField]
    private float runningCaloriesDraw = 650f;


    [Header("Thirst Settings")]

    [SerializeField]
    private float maxThirst = 3000f;

    [SerializeField]
    private float restThirstDraw = 160f;

    [SerializeField]
    private float walkingThirstDraw = 360f;

    [SerializeField]
    private float runningThirstDraw = 800f;

    
    private float previousTime = 0f;

    private float dayTimeDelta = 0f;


    private float timeKeep = 0f;

    void Start()
    {
        previousTime = timeManager.TimeOfDay;
    }

    // Update is called once per frame
    void Update()
    {
        dayTimeDelta = Mathf.Clamp(Mathf.Max(timeManager.TimeOfDay - previousTime, 0f), 0f, 1f);
        
        timeKeep += Time.deltaTime;

        if (timeKeep < refreshTime)
            return;

        timeKeep = 0f;

        if (movementController.IsRunning)
        {
            Calories -= dayTimeDelta * runningCaloriesDraw;
            ThirstLevel -= dayTimeDelta * runningThirstDraw;
            return;
        }
        else if (movementController.IsMoving)
        {
            Calories -= dayTimeDelta * walkingCaloriesDraw;
            ThirstLevel -= dayTimeDelta * walkingThirstDraw;
            return;
        }
        else
        {
            Calories -= dayTimeDelta * restCaloriesDraw;
            ThirstLevel -= dayTimeDelta * restThirstDraw;
        }

        Calories = Mathf.Clamp(Calories, 0f, maxCalories);
        ThirstLevel = Mathf.Clamp(ThirstLevel, 0f, maxThirst);

        previousTime = timeManager.TimeOfDay;

        Debug.Log($"Hunger: {Calories}, Thirst: {ThirstLevel},  Time Delta: {dayTimeDelta}");
    }

    public void AddThirst(float thirst)
    {
        ThirstLevel += thirst;

        ThirstLevel = Mathf.Clamp(ThirstLevel, 0f, maxThirst);
    }

    public void AddCalories(float calories)
    {
        Calories += calories;

        Calories = Mathf.Clamp(Calories, 0f, maxCalories);
    }
}
