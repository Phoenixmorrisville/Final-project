
using UnityEngine;
using UnityEngine.UI;

public class InputDisplay : MonoBehaviour
{
    [Header("Car")]
    public CarController car;

    [Header("Input Indicators")]
    public Image wIndicator;
    public Image aIndicator;
    public Image sIndicator;
    public Image dIndicator;
    public Image brakeIndicator;

    [Header("Colors")]
    public Color normalColor = Color.gray;
    public Color pressedColor = Color.cyan;

    void Update()
    {
        if (car == null)
            return;

        Vector2 input = car.MovementInput;

        // Acceleration
        SetIndicator(wIndicator, input.y > 0.1f);

        // Reverse
        SetIndicator(sIndicator, input.y < -0.1f);

        // Steering
        SetIndicator(aIndicator, input.x < -0.1f);
        SetIndicator(dIndicator, input.x > 0.1f);

        // Braking
        SetIndicator(brakeIndicator, car.isBraking);
    }

    void SetIndicator(Image indicator, bool pressed)
    {
        if (indicator == null)
            return;

        indicator.color = pressed
            ? pressedColor
            : normalColor;
    }

    public void SetCar(CarController selectedCar)
    {
        car = selectedCar;
    }
}
