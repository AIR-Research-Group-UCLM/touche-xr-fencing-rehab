using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class CalibrationStart : MonoBehaviour
{
    public TMP_Text explanationText;
    public Button startButton;
    public TMP_Text calibrationText;
    public TMP_Text countdownText;

    private void Start()
    {
        calibrationText.gameObject.SetActive(false);
        countdownText.gameObject.SetActive(false);

        startButton.onClick.AddListener(StartCalibration);
    }

    void StartCalibration()
    {
        explanationText.gameObject.SetActive(false);
        startButton.gameObject.SetActive(false);

        calibrationText.text = "Starting calibration";
        calibrationText.gameObject.SetActive(true);

        StartCoroutine(CountdownRoutine());
    }

    IEnumerator CountdownRoutine()
    {
        countdownText.gameObject.SetActive(true);

        int count = 5;

        while (count > 0)
        {
            countdownText.text = count.ToString();
            yield return new WaitForSeconds(1f);
            count--;
        }

        countdownText.text = "GO!";
        yield return new WaitForSeconds(1f);

        // SCENE CHANGE HERE
        SceneManager.LoadScene("Calibration");
    }
}
