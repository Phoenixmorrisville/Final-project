
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CarHUD : MonoBehaviour
{
    public CarController car;

    [Header("Speedometer")]
    public TextMeshProUGUI speedText;
    public Image speedBar;

    [Header("Other UI")]
    public TextMeshProUGUI obstacleText;
    public GameObject brakeIndicator;
    public Image resetBar;

    // Connect the HUD to the selected car.
    public void SetCar(CarController selectedCar)
    {
        car = selectedCar;
    }

    void Update()
    {
        // Don't update until the car has spawned.
        if (car == null)
            return;

        // CarController already measures speed in MPH.
        float speedMPH = car.currentSpeed;

        // Update speedometer.
        if (speedText != null)
        {
            speedText.text =
                Mathf.RoundToInt(speedMPH) + " MPH";
        }

        // Update speed bar.
        if (speedBar != null)
        {
            speedBar.fillAmount = Mathf.Clamp01(
                speedMPH / Mathf.Max(car.topSpeed, 0.01f)
            );
        }

        // Update obstacle counter.
        if (obstacleText != null)
        {
            obstacleText.text =
                "Obstacles Hit: " + car.obstacleHits;
        }

        // Show brake indicator.
        if (brakeIndicator != null)
        {
            brakeIndicator.SetActive(car.isBraking);
        }
        // Update speed bar.
        if (resetBar != null)
        {
            resetBar.fillAmount = Mathf.Clamp01(car.resetProgress / Mathf.Max(car.resetHoldTime, 0.01f));
        }
        
    }
}
