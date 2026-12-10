using UnityEngine;
using UnityEngine.UI;

public class LanderFuel : MonoBehaviour
{
    [Header("Fuel Settings")]
    [SerializeField] private float maxFuel = 100f;
    [SerializeField] private float fuelConsumptionRate = 15f; // fuel per second while thrusting

    [Header("UI References")]
    [SerializeField] private Slider fuelSlider;   // optional
    [SerializeField] private Text fuelText;       // optional
    [SerializeField] private Gradient fuelGradient; // optional color gradient

    [Header("Thrust Settings")]
    [SerializeField] private KeyCode thrustKey = KeyCode.Space; // your main thrust key

    private float currentFuel;
    private Rigidbody2D rb;

    // Public read-only values for other scripts
    public float CurrentFuel => currentFuel;
    public float MaxFuel => maxFuel;
    public bool HasFuel => currentFuel > 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentFuel = maxFuel;
    }

    private void Start()
    {
        UpdateUI();
    }

    private void Update()
    {
        // Only consume fuel if:
        // 1. Player is holding the thrust key
        // 2. We still have fuel
        // 3. (Optional) the lander is enabled / player-controlled
        bool playerThrusting = Input.GetKey(thrustKey);

        if (playerThrusting && HasFuel)
        {
            ConsumeFuel(fuelConsumptionRate * Time.deltaTime);
            UpdateUI();
        }
    }

    /// <summary>Deducts fuel. Returns false if out of fuel.</summary>
    public bool ConsumeFuel(float amount)
    {
        if (currentFuel <= 0f) return false;

        currentFuel = Mathf.Max(0f, currentFuel - amount);
        UpdateUI();
        return true;
    }

    /// <summary>Adds fuel (e.g. for pickups).</summary>
    public void Refuel(float amount)
    {
        currentFuel = Mathf.Min(maxFuel, currentFuel + amount);
        UpdateUI();
    }

    private void UpdateUI()
    {
        float normalized = maxFuel > 0 ? currentFuel / maxFuel : 0f;

        if (fuelSlider != null)
        {
            fuelSlider.value = normalized;
        }

        if (fuelText != null)
        {
            fuelText.text = $"Fuel: {Mathf.CeilToInt(currentFuel)}";
        }
    }
}