using UnityEngine;

public class PlayerNeeds : MonoBehaviour
{
    [SerializeField]
    private PlayerMovementController movementController;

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


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
