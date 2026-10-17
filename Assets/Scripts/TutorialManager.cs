using UnityEngine;
using TMPro;
using System.Collections;

public class TutorialManager : MonoBehaviour
{
    public bool isTutorialActive = false;
    private Coroutine tutorialCoroutine;

    [Header("Tutorial Configuration")]
    public TextMeshProUGUI tutorialText;
    public GameObject tutorialCanvas;
    public GameObject defenseHologram;
    
    [Header("Game References")]
    public GameObject balloonPrefab;
    public CutBalloon playerSword;
    public GameManager mainSpawner;
    public Transform playerPosition;

    public void StartTutorial()
    {
        isTutorialActive = true;
        if (tutorialCoroutine != null) StopCoroutine(tutorialCoroutine);
        tutorialCoroutine = StartCoroutine(TutorialSequence());
    }

    public void StopTutorial()
    {
        if (tutorialCoroutine != null)
        {
            StopCoroutine(tutorialCoroutine);
            tutorialCoroutine = null;
        }
        isTutorialActive = false;
        if (tutorialCanvas != null) tutorialCanvas.SetActive(false);
        if (defenseHologram != null) defenseHologram.SetActive(false);
    }

    private IEnumerator TutorialSequence()
    {
        playerSword.ResetWeapon();
        defenseHologram.SetActive(false);
        tutorialCanvas.SetActive(true);
        ScoreManager.instance.ToggleStateDisplay(true);

        tutorialText.text = "Welcome to the tutorial!";
        yield return new WaitForSeconds(3f);

        tutorialText.text = "A balloon will appear. Get ready!";
        yield return new WaitForSeconds(3f);

        Vector3 spawnPos = new Vector3(playerPosition.position.x, 0f, playerPosition.position.z + 1.2f);
        GameObject tutorialBalloon1 = Instantiate(balloonPrefab, spawnPos, Quaternion.identity);
        FloatingBalloon fb1 = tutorialBalloon1.GetComponent<FloatingBalloon>();
        fb1.stopAtHeight = true;
        fb1.targetHeight = 0.6f;

        yield return new WaitForSeconds(2f);

        tutorialText.text = "Pop the balloon!";

        while (tutorialBalloon1 != null)
        {
            yield return null; 
        }

        tutorialText.text = "Notice the 'Unloaded' text?\nYou must return to the defense position.";
        yield return new WaitForSeconds(5f);

        defenseHologram.SetActive(true);
        tutorialText.text = "Bring the sword to the green hologram \non your chest to reload.";

        while (!playerSword.isArmed)
        {
            yield return null;
        }

        defenseHologram.SetActive(false);
        tutorialText.text = "Great! The sword is 'Loaded' again.";
        yield return new WaitForSeconds(4f);

        tutorialText.text = "Let's try it one more time.";
        GameObject tutorialBalloon2 = Instantiate(balloonPrefab, spawnPos, Quaternion.identity);
        tutorialBalloon2.GetComponent<FloatingBalloon>().stopAtHeight = true;
        tutorialBalloon2.GetComponent<FloatingBalloon>().targetHeight = 0.6f;
        
        yield return new WaitForSeconds(4f);
        tutorialText.text = "Pop it!";

        while (tutorialBalloon2 != null) yield return null;

        tutorialText.text = "Reload your sword again!";
        defenseHologram.SetActive(true);

        while (!playerSword.isArmed) yield return null;
        
        defenseHologram.SetActive(false);

        tutorialText.text = "Awesome! Now practice for 10 seconds.";
        yield return new WaitForSeconds(4f);
        
        tutorialText.text = "Practice mode!";
        ScoreManager.instance.ToggleScoreDisplay(true);
        mainSpawner.StartSpawning("balloons");

        yield return new WaitForSeconds(10f);

        tutorialText.text = "Tutorial completed!";
        yield return new WaitForSeconds(3f);
        mainSpawner.ReturnToMenu("balloons");
    }
}