
using UnityEngine;

public class CarAudio : MonoBehaviour
{
    [Header("Car References")]
    public CarController car;

    [Header("Audio Sources")]
    public AudioSource idleAudio;
    public AudioSource accelerationAudio;

    [Header("Engine Pitch")]
    public float minPitch = 0.8f;
    public float maxPitch = 1.8f;

    [Header("Volume Settings")]
    public float idleVolume = 0.7f;
    public float accelerationVolume = 1f;
    public float fadeSpeed = 2f;

    void Start()
    {
        if (car == null)
            car = GetComponent<CarController>();

        if (car == null ||
            idleAudio == null ||
            accelerationAudio == null)
        {
            Debug.LogError("CarAudio is missing references!");
            enabled = false;
            return;
        }

        // Set both sounds to loop.
        idleAudio.loop = true;
        accelerationAudio.loop = true;

        // Start with idle sound.
        idleAudio.volume = idleVolume;
        accelerationAudio.volume = 0f;

        idleAudio.Play();
        accelerationAudio.Play();
    }

    void Update()
    {
        if (car == null)
            return;

        // Check whether the player is accelerating.
        bool accelerating =
            Mathf.Abs(car.ThrottleInput) > 0.1f &&
            !car.isBraking;

        // Get speed as a percentage of top speed.
        float speedPercent = Mathf.Clamp01(
            car.currentSpeed / Mathf.Max(car.topSpeed, 0.01f)
        );

        // Higher speed increases engine pitch.
        float targetPitch = Mathf.Lerp(
            minPitch,
            maxPitch,
            speedPercent
        );

        // Smoothly adjust acceleration pitch.
        accelerationAudio.pitch = Mathf.Lerp(
            accelerationAudio.pitch,
            targetPitch,
            Time.deltaTime * 3f
        );

        // Choose target volumes.
        float targetIdleVolume =
            accelerating ? 0.2f : idleVolume;

        float targetAccelerationVolume =
            accelerating ? accelerationVolume : 0f;

        // Fade idle sound.
        idleAudio.volume = Mathf.MoveTowards(
            idleAudio.volume,
            targetIdleVolume,
            fadeSpeed * Time.deltaTime
        );

        // Fade acceleration sound.
        accelerationAudio.volume = Mathf.MoveTowards(
            accelerationAudio.volume,
            targetAccelerationVolume,
            fadeSpeed * Time.deltaTime
        );
    }
}
