
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class RaceProgress : MonoBehaviour
{
    [Header("Race Settings")]
    public int totalCheckpoints = 3;

    [Header("Race UI")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI checkpointText;
    public TextMeshProUGUI bestTimeText;
    public GameObject resultsPanel;
    public TextMeshProUGUI resultText;

    private GameObject activeCar;
    private int nextCheckpoint = 0;

    private float startTime;
    private float elapsedTime;

    private bool raceRunning = false;
    private bool raceFinished = false;

    private string saveKey;

    // Called by RaceManager after spawning the car.
    public void StartRace(GameObject car)
    {
        if (car == null)
        {
            Debug.LogError("Cannot start race: no car!");
            return;
        }

        activeCar = car;

        nextCheckpoint = 0;
        elapsedTime = 0f;
        startTime = Time.time;

        raceRunning = true;
        raceFinished = false;

        // Separate times for each car and track.
        string trackName =
            SceneManager.GetActiveScene().name;

        saveKey = "Race_" + trackName +
                  "_Car_" + GameSelection.selectedCar;

        if (resultsPanel != null)
            resultsPanel.SetActive(false);

        UpdateCheckpointUI();
        UpdateBestTimeUI();
        UpdateTimerUI();

        Debug.Log("Race started!");
    }

    void Update()
    {
        if (!raceRunning || raceFinished)
            return;

        elapsedTime = Time.time - startTime;

        UpdateTimerUI();
    }

    // Called by checkpoint trigger objects.


    public void CrossCheckpoint(
        int checkpointIndex,
        Collider other,
        Transform checkpointTransform)
    {
        // Make sure the correct player's car entered.
        if (!IsPlayersCar(other))
            return;

        // Checkpoints must be completed in order.
        if (checkpointIndex != nextCheckpoint)
        {
            Debug.Log("Wrong checkpoint order!");
            return;
        }

        // Complete the checkpoint.
        nextCheckpoint++;

        UpdateCheckpointUI();

        // Save this checkpoint as the reset location.
        CarController controller =
            activeCar.GetComponent<CarController>();

        if (controller != null && checkpointTransform != null)
        {
            controller.SetResetPoint(checkpointTransform);
        }

        Debug.Log(
            "Checkpoint completed: " + nextCheckpoint
        );
    }

// Called by the finish-line trigger.
public void CrossFinishLine(Collider other)
    {
        if (!IsPlayersCar(other))
            return;

        // All checkpoints are required.
        if (nextCheckpoint < totalCheckpoints)
        {
            Debug.Log(
                "Finish denied: missing checkpoints!"
            );
            return;
        }

        FinishRace();
    }

    bool IsPlayersCar(Collider other)
    {
        if (!raceRunning || raceFinished ||
            activeCar == null || other == null)
            return false;

        // Finds the Rigidbody belonging to the
        // car, even if a child collider enters.
        Rigidbody hitBody = other.attachedRigidbody;

        if (hitBody == null)
            return false;

        return hitBody.gameObject == activeCar;
    }

    void FinishRace()
    {
        elapsedTime = Time.time - startTime;

        raceRunning = false;
        raceFinished = true;

        // Save the latest race time.
        PlayerPrefs.SetFloat(
            saveKey + "_Last",
            elapsedTime
        );

        // Save the personal best if improved.
        float bestTime = PlayerPrefs.GetFloat(
            saveKey + "_Best",
            float.MaxValue
        );

        bool newRecord = elapsedTime < bestTime;

        if (newRecord)
        {
            bestTime = elapsedTime;

            PlayerPrefs.SetFloat(
                saveKey + "_Best",
                bestTime
            );
        }

        PlayerPrefs.Save();

        UpdateTimerUI();
        UpdateBestTimeUI();

        if (resultsPanel != null)
            resultsPanel.SetActive(true);

        if (resultText != null)
        {
            resultText.text =
                "RACE FINISHED!\n" +
                "Time: " + FormatTime(elapsedTime) +
                "\nBest: " + FormatTime(bestTime) +
                (newRecord ? "\nNEW RECORD!" : "");
        }

        Debug.Log(
            "Race finished: " + elapsedTime
        );
    }
    public void Return()
    {
        SceneManager.LoadScene("Start");
    }
    public void PlayAgain(string trackName)
    {
        GameSelection.selectedTrack = trackName;

        Debug.Log("Selected Track: " + trackName);

        SceneManager.LoadScene(trackName);
    }
    void UpdateTimerUI()
    {
        if (timerText != null)
            timerText.text = FormatTime(elapsedTime);
    }

    void UpdateCheckpointUI()
    {
        if (checkpointText != null)
        {
            checkpointText.text =
                "Checkpoints: " + nextCheckpoint +
                "/" + totalCheckpoints;
        }
    }

    void UpdateBestTimeUI()
    {
        if (bestTimeText == null)
            return;

        if (PlayerPrefs.HasKey(saveKey + "_Best"))
        {
            float best = PlayerPrefs.GetFloat(
                saveKey + "_Best"
            );

            bestTimeText.text =
                "Best: " + FormatTime(best);
        }
        else
        {
            bestTimeText.text = "Best: --:--.--";
        }
    }

    string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        int hundredths =
            Mathf.FloorToInt((time * 100f) % 100f);

        return string.Format(
            "{0:00}:{1:00}.{2:00}",
            minutes, seconds, hundredths
        );
    }
}
