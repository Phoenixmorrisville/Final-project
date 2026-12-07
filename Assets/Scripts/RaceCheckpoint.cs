
using UnityEngine;

public class RaceCheckpoint : MonoBehaviour
{
    public RaceProgress raceProgress;

    [Header("Checkpoint Settings")]
    public int checkpointIndex = 0;
    public bool isFinishLine = false;

    void OnTriggerEnter(Collider other)
    {
        if (raceProgress == null)
            return;

        if (isFinishLine)
        {
            raceProgress.CrossFinishLine(other);
        }
        else
        {
            raceProgress.CrossCheckpoint(
                checkpointIndex,
                other,
                transform
            );
        }
    }
}

