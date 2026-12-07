
using UnityEngine;

public class RaceManager : MonoBehaviour
{
    [Header("Input Display")]
    public InputDisplay inputDisplay;

    [Header("Available Cars")]
    public GameObject[] carPrefabs;

    [Header("Spawn Point")]
    public Transform spawnPoint;

    [Header("Racing HUD")]
    public CarHUD carHUD;

    [Header("Race Progress")]
    public RaceProgress raceProgress;

    //[Header("Race Camera")]
    //public RaceCameraFollow raceCamera;

    [Header("Current Car")]
    public GameObject activeCar;

    void Start()
    {
        SpawnCar();
    }

    void SpawnCar()
    {
        int selectedCar = GameSelection.selectedCar;

        // Check the selected car index.
        if (selectedCar < 0 ||
            selectedCar >= carPrefabs.Length)
        {
            Debug.LogError("Invalid car selection!");
            return;
        }

        if (carPrefabs[selectedCar] == null ||
            spawnPoint == null)
        {
            Debug.LogError(
                "Missing car prefab or spawn point!"
            );
            return;
        }

        // Spawn the selected car.
        activeCar = Instantiate(
            carPrefabs[selectedCar],
            spawnPoint.position,
            spawnPoint.rotation
        );
        if (raceProgress != null)
        {
            raceProgress.StartRace(activeCar);
        }
        



        // Get the spawned car's controller.
        CarController controller =
            activeCar.GetComponent<CarController>();
        //connects input display to the car
        if (inputDisplay != null && controller != null)
        {
            inputDisplay.SetCar(controller);
        }
        // Connect the HUD to this car.
        if (carHUD != null && controller != null)
        {
            carHUD.SetCar(controller);
        }
        else
        {
            Debug.LogWarning(
                "HUD or CarController is missing!"
            );
        }
        //checks controller exists before setting the reset point
        if (controller != null)
        {
            controller.SetResetPoint(spawnPoint);
        }

        // Connect camera to the spawned car.
        //if (raceCamera != null)
        //{
        //raceCamera.target = activeCar.transform;
        //}

        Debug.Log(
            "Race started with: " + activeCar.name
        );
    }
}
