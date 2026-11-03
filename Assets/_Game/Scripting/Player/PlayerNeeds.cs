using Assets._Game.Scripting.GameManagement.SaveManager;
using UnityEngine;

public class PlayerNeeds : MonoBehaviour
{
    [SerializeField]
    private PlayerMovementController movementController;

    private readonly TimeManager timeManager = TimeManager.Instance;

    /// <summary>
    /// Normalized 0-1 hunger level
    /// </summary>
    public float CaloriesNormalized => Calories / maxCalories;

    /// <summary>
    /// Hunger level in kcals
    /// </summary>
    public float Calories { get; private set; }

    /// <summary>
    /// Normalized 0-1 thirst level
    /// </summary>
    public float ThirstNormalized => ThirstLevel / maxThirst;

    /// <summary>
    /// Thirst level in mls
    /// </summary>
    public float ThirstLevel { get; private set; }


    [Header("Time Settings")]

    [SerializeField]
    private float refreshTime = 0.5f;

    [Header("Hunger Settings")]

    [SerializeField]
    private float maxCalories = 3000f;

    [SerializeField]
    private float restCaloriesDraw = 100f;

    [SerializeField]
    private float walkingCaloriesDraw = 150f;

    [SerializeField]
    private float runningCaloriesDraw = 220f;


    [Header("Thirst Settings")]

    [SerializeField]
    private float maxThirst = 3000f;

    [SerializeField]
    private float restThirstDraw = 110f;

    [SerializeField]
    private float walkingThirstDraw = 160f;

    [SerializeField]
    private float runningThirstDraw = 250f;

    
    private float previousTime = 0f;

    private float dayTimeDelta = 0f;


    private float timeKeep = 0f;

    void Start()
    {
        previousTime = timeManager.TimeOfDay;

        LoadNeedValues();
    }

    // Update is called once per frame
    void Update()
    {
        timeKeep += Time.deltaTime;

        if (timeKeep < refreshTime)
            return;

        timeKeep = 0f;

        dayTimeDelta = timeManager.TimeOfDay - previousTime;

        if (dayTimeDelta < 0f)
            dayTimeDelta += 1f;

        if (movementController.IsRunning)
        {
            Calories -= dayTimeDelta * runningCaloriesDraw;
            ThirstLevel -= dayTimeDelta * runningThirstDraw;
        }
        else if (movementController.IsMoving)
        {
            Calories -= dayTimeDelta * walkingCaloriesDraw;
            ThirstLevel -= dayTimeDelta * walkingThirstDraw;
        }
        else
        {
            Calories -= dayTimeDelta * restCaloriesDraw;
            ThirstLevel -= dayTimeDelta * restThirstDraw;
        }

        Calories = Mathf.Clamp(Calories, 0f, maxCalories);
        ThirstLevel = Mathf.Clamp(ThirstLevel, 0f, maxThirst);

        previousTime = timeManager.TimeOfDay;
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

    public void LoadNeedValues()
    {
        ThirstLevel = SessionManager.Instance.State.ThirstLevel;
        Calories = SessionManager.Instance.State.Calories;
    }

    public void SaveNeedValues()
    {
        SessionManager.Instance.State.ThirstLevel = ThirstLevel;
        SessionManager.Instance.State.Calories = Calories;
    }

    private void OnDestroy()
    {
        SaveNeedValues();
    }
}
