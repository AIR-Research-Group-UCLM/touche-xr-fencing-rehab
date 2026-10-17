using UnityEngine;
using TMPro;

public class CalibrationStatusLabel : MonoBehaviour
{
    [Header("Text to update")]
    [Tooltip("If empty, uses the TextMeshProUGUI on this same object.")]
    public TextMeshProUGUI label;

    [Header("Messages (editable for language)")]
    [TextArea] public string noneText = "No calibration: run CALIBRATION";
    [Tooltip("{0} = subject, {1} = date/time")]
    [TextArea] public string oldText = "Calibration NOT valid (previous session): {0} — {1}";
    [Tooltip("{0} = subject, {1} = date/time")]
    [TextArea] public string okFormat = "Active calibration: {0} — {1}";

    [Header("Colors")]
    public Color okColor = new Color(0.3f, 0.9f, 0.4f);
    public Color warningColor = new Color(1f, 0.75f, 0.2f);

    [Header("Refresh")]
    [Tooltip("How often (in seconds) to re-check the status")]
    public float refreshInterval = 1f;

    [Header("Visibility")]
    [Tooltip("If enabled, the label stays hidden and appears only when you press a button.")]
    public bool showOnlyOnRequest = true;
    [Tooltip("For how many seconds it stays visible when triggered")]
    public float visibleDuration = 3f;

    private float timer;
    private float hideAt = -1f;

    void Start()
    {
        if (label == null) label = GetComponent<TextMeshProUGUI>();

        if (showOnlyOnRequest && label != null)
            label.text = "";
        else
            Refresh();
    }

    void Update()
    {
        // Hide when the time runs out
        if (hideAt > 0f && Time.time >= hideAt)
        {
            hideAt = -1f;
            if (label != null) label.text = "";
            return;
        }

        // Refresh only if it's visible (or if it's always visible)
        bool visible = !showOnlyOnRequest || hideAt > 0f;
        if (!visible) return;

        timer += Time.deltaTime;
        if (timer < refreshInterval) return;
        timer = 0f;
        Refresh();
    }

    public void ShowTemporarily()
    {
        hideAt = Time.time + visibleDuration;
        Refresh();
    }

    public void Refresh()
    {
        if (label == null) return;

        label.text = CalibrationSession.GetStatusText(noneText, oldText, okFormat);
        label.color = CalibrationSession.IsValidForThisSession() ? okColor : warningColor;
    }
}
