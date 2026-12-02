
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject mainMenuPanel;
    public GameObject carSelectionPanel;
    public GameObject courseSelectionPanel;

    void Start()
    {
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        carSelectionPanel.SetActive(false);
        courseSelectionPanel.SetActive(false);
    }

    public void ShowCarSelection()
    {
        mainMenuPanel.SetActive(false);
        carSelectionPanel.SetActive(true);
        courseSelectionPanel.SetActive(false);
    }

    public void SelectCar(int carIndex)
    {
        GameSelection.selectedCar = carIndex;

        Debug.Log("Selected Car: " + carIndex);

        ShowCourseSelection();
    }

    public void ShowCourseSelection()
    {
        mainMenuPanel.SetActive(false);
        carSelectionPanel.SetActive(false);
        courseSelectionPanel.SetActive(true);
    }

    public void SelectCourse(string trackName)
    {
        GameSelection.selectedTrack = trackName;

        Debug.Log("Selected Track: " + trackName);

        SceneManager.LoadScene(trackName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
