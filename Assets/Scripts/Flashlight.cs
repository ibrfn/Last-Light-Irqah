using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Flashlight : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Slider batterySlider;
    [SerializeField] private Image batteryImage;
    [SerializeField] private Image sanityImage;
    [SerializeField] private Slider sanitySlider;

    [Header("Flashlight Settings")]
    [SerializeField] private GameObject flashlightObject;
    [SerializeField] private Light flashlightLight;
    [SerializeField] private Renderer flashlightRenderer;
    [SerializeField] private float maxBattery = 100f;
    [SerializeField] private float drainRate = 1f;
    [SerializeField] private float lowBatteryThreshold = 20f;

    [Header("Sound FX")]
    [SerializeField] private AudioClip turnOnSound;
    [SerializeField] private AudioClip turnOffSound;
    [SerializeField] private AudioClip lowBatterySound;

    [Header("Pickup System")]
    [SerializeField] private bool hasFlashlight = true;
    [SerializeField] private GameObject flashlightUIIndicator;

    private float currentBattery;
    private bool isFlashlightOn;
    private bool isLowBatteryWarningPlayed;
    private bool restarting;

    private void Start()
    {
        currentBattery = maxBattery;
        hasFlashlight = true;

        if (sanityImage != null)
            sanityImage.gameObject.SetActive(false);

        if (sanitySlider != null)
            sanitySlider.gameObject.SetActive(false);

        SetFlashlightState(false);
        UpdateBatteryUI();
        UpdateFlashlightUI();
    }

    private void Update()
    {
        if (Input.GetButtonDown("F") && hasFlashlight && !restarting)
            ToggleFlashlight();

        if (hasFlashlight && isFlashlightOn && !restarting)
            DrainBattery();
    }

    private void ToggleFlashlight()
    {
        if (!isFlashlightOn && currentBattery <= 0f)
            return;

        SetFlashlightState(!isFlashlightOn);

        SoundFXManager.Instance?.PlaySoundFXClip(
            isFlashlightOn ? turnOnSound : turnOffSound,
            transform,
            0.5f);
    }

    private void SetFlashlightState(bool state)
    {
        isFlashlightOn = state;

        if (flashlightObject != null)
            flashlightObject.SetActive(state);

        if (flashlightLight != null)
            flashlightLight.enabled = state;

        if (flashlightRenderer != null)
            flashlightRenderer.enabled = state;
    }

    private void DrainBattery()
    {
        currentBattery -= drainRate * Time.deltaTime;

        if (currentBattery <= 0f)
        {
            currentBattery = 0f;
            UpdateBatteryUI();
            SetFlashlightState(false);
            RestartFromBeginning();
            return;
        }

        UpdateBatteryUI();

        if (currentBattery <= lowBatteryThreshold && !isLowBatteryWarningPlayed)
        {
            SoundFXManager.Instance?.PlaySoundFXClip(lowBatterySound, transform, 0.2f);
            isLowBatteryWarningPlayed = true;
        }

        if (currentBattery > lowBatteryThreshold)
            isLowBatteryWarningPlayed = false;
    }

    private void RestartFromBeginning()
    {
        if (restarting)
            return;

        restarting = true;
        Debug.Log("Flashlight battery is empty. Restarting from the beginning.");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GiveFlashlight()
    {
        hasFlashlight = true;
        UpdateFlashlightUI();
    }

    public void RechargeBattery(float amount)
    {
        currentBattery = Mathf.Min(currentBattery + amount, maxBattery);
        UpdateBatteryUI();
    }

    public bool HasFlashlight()
    {
        return hasFlashlight;
    }

    // Compatibility methods for the old enemy script.
    // The enemy is disabled in Last Light: Irqah, so sanity is always treated as full.
    public float GetSanity()
    {
        return 100f;
    }

    public float GetSanityPercentage()
    {
        return 1f;
    }

    private void UpdateBatteryUI()
    {
        if (batterySlider != null)
            batterySlider.value = currentBattery / maxBattery;

        if (batteryImage != null)
        {
            if (currentBattery > 50f)
                batteryImage.color = Color.green;
            else if (currentBattery > 20f)
                batteryImage.color = Color.yellow;
            else
                batteryImage.color = Color.red;
        }
    }

    private void UpdateFlashlightUI()
    {
        if (flashlightUIIndicator != null)
            flashlightUIIndicator.SetActive(hasFlashlight);
    }
}
