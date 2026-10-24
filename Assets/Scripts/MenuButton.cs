using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public enum MenuButtonAction { StartGame, NavigateMenu, ToggleMR, ToggleMusic, SetDifficulty, LoadScene, SetDominantHand }


public class MenuButton : MonoBehaviour
{
    [Header("Button Configuration")]
    public MenuButtonAction actionType;
    
    [Header("StartGame options")]
    public string gameMode; 
    
    [Header("NavigateMenu options")]
    public GameObject currentMenu;
    public GameObject targetMenu;

    [Header("SetDifficulty options")]
    public DifficultyLevel difficultyLevel;
    public string gameModeForDifficulty;

    [Header("LoadScene options")]
    public string sceneToLoad;

    [Header("SetDominantHand options")]
    public DominantHand handToSet = DominantHand.Right;

    [Header("Activation")]
    public string activatorTag = "Sword";
    public string activatorName = "";
    private float cooldownDuration = 0.6f;


    // [Header("Visibility")]
    // [Tooltip("If active, the button is hidden until a valid calibration exists for this session.")]
    // public bool showOnlyAfterCalibration = false;
    // public float appearDelay = 1f;

    [Header("Safety & Calibration")]
    [Tooltip("If active, the button won't work unless there is a valid calibration for this session.")]
    public bool requiresCalibration = false;
    public TextMeshProUGUI messageText;
    [TextArea]
    public string missingCalibrationMessage = "Calibration required before starting";
    public float messageDuration = 3f;
    public CalibrationStatusLabel statusLabel;

    private static float globalLastHitTime = 0f;
    private Coroutine messageRoutine;

    // --- Internal State ---
    private Renderer rend;
    private Collider col;
    private bool visible = true;
    private float readySince = -1f;

    void Awake()
    {
        rend = GetComponentInChildren<Renderer>();
        col = GetComponent<Collider>();
    }

    // void Start()
    // {
    //     if (showOnlyAfterCalibration)
    //     {
    //         SetVisible(false);
    //     }
    // }

    // void Update()
    // {
    //     if (showOnlyAfterCalibration && !visible)
    //     {
    //         if (CalibrationSession.IsValidForThisSession())
    //         {
    //             if (readySince < 0f) readySince = Time.time;
    //             if (Time.time - readySince >= appearDelay)
    //                 SetVisible(true);
    //         }
    //         else
    //         {
    //             readySince = -1f;
    //         }
    //     }
    // }

    void OnTriggerEnter(Collider other)
    {
        if (!visible) return;
        if (!IsActivator(other)) return;

        if (Time.time - globalLastHitTime < cooldownDuration) return;
        globalLastHitTime = Time.time;

        if (HapticManager.instance != null)
        {
            HapticManager.instance.TriggerVibration(0.5f, 0.5f, 0.1f);
        }

        if (statusLabel != null) statusLabel.ShowTemporarily();

        if (requiresCalibration && !CalibrationSession.IsValidForThisSession())
        {
            Debug.LogWarning($"[MenuButton] Missing or old calibration session: action {actionType} aborted.");
            ShowMessage(missingCalibrationMessage);
            return;
        }

        ExecuteAction();
    }

    private void ExecuteAction()
    {
        switch (actionType)
        {
            case MenuButtonAction.StartGame:
                if (GameManager.instance != null)
                    GameManager.instance.StartSpawning(gameMode);
                if (currentMenu != null) currentMenu.SetActive(false);
                if (targetMenu != null) targetMenu.SetActive(true);
                break;

            case MenuButtonAction.NavigateMenu:
                if (currentMenu != null) currentMenu.SetActive(false);
                if (targetMenu != null) targetMenu.SetActive(true);
                break;

            case MenuButtonAction.ToggleMR:
                if (MRManager.instance != null)
                    MRManager.instance.ToggleMR();
                break;

            case MenuButtonAction.ToggleMusic:
                if (AudioManager.instance != null)
                    AudioManager.instance.ToggleMute();
                break;
                
            case MenuButtonAction.SetDifficulty:
                if (DifficultyManager.instance != null)
                {
                    if (!string.IsNullOrEmpty(gameModeForDifficulty))
                    {
                        DifficultyManager.instance.SaveDifficultyForGame(gameModeForDifficulty, difficultyLevel);
                    }
                    else
                    {
                        switch (difficultyLevel)
                        {
                            case DifficultyLevel.Easy: DifficultyManager.instance.SetDifficultyEasy(); break;
                            case DifficultyLevel.Medium: DifficultyManager.instance.SetDifficultyMedium(); break;
                            case DifficultyLevel.High: DifficultyManager.instance.SetDifficultyHigh(); break;
                        }
                    }
                }
                if (currentMenu != null) currentMenu.SetActive(false);
                if (targetMenu != null) targetMenu.SetActive(true);
                break;
                
            case MenuButtonAction.LoadScene:
                if (!string.IsNullOrEmpty(sceneToLoad))
                {
                    SceneManager.LoadScene(sceneToLoad);
                }
                break;

            case MenuButtonAction.SetDominantHand:
                if (HapticManager.instance != null)
                {
                    HapticManager.instance.SetDominantHand(handToSet);
                }

                if (currentMenu != null) currentMenu.SetActive(false);
                if (targetMenu != null) targetMenu.SetActive(true);
                break;
        }

    }

    private bool IsActivator(Collider other)
    {
        if (!string.IsNullOrEmpty(activatorName) && other.name.Contains(activatorName))
            return true;
        if (!string.IsNullOrEmpty(activatorTag) && other.CompareTag(activatorTag))
            return true;
        return false;
    }


    public void SetVisible(bool show)
    {
        visible = show;
        if (rend != null) rend.enabled = show;
        if (col != null) col.enabled = show;

        foreach (Transform child in transform)
            child.gameObject.SetActive(show);
    }

    private void ShowMessage(string msg)
    {
        if (messageText == null) return;
        if (messageRoutine != null) StopCoroutine(messageRoutine);
        messageRoutine = StartCoroutine(MessageRoutine(msg));
    }

    private IEnumerator MessageRoutine(string msg)
    {
        messageText.text = msg;
        messageText.gameObject.SetActive(true);
        yield return new WaitForSeconds(messageDuration);
        messageText.text = "";
        messageRoutine = null;
    }
}