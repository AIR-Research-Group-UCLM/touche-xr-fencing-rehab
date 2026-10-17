using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CalibrationManager : MonoBehaviour
{
    [Header("Tracking references (drag them from the Hierarchy)")]
    public Transform head;      // CenterEyeAnchor
    public Transform hand;      // RightHandAnchor
    public Transform swordTip;  // Sword_tip

    [Header("UI Instructions")]
    public TextMeshProUGUI istruzioniText;

    [Header("3D arrow indicator")]
    [Tooltip("Arrow material (recommended: URP/Unlit). If empty, I create one.")]
    public Material arrowMaterial;
    [Tooltip("Distance of the arrow in front of the guard (meters) - same plane as the text")]
    public float arrowDistance = 1.0f;
    [Tooltip("Scale of the arrow")]
    public float arrowScale = 1.0f;
    [Tooltip("Color used if the material is not assigned")]
    public Color arrowColor = new Color(1f, 0.82f, 0.1f);

    [Header("Timings (seconds)")]
    public float prepareSeconds = 4f;
    public float repCountdownSeconds = 3f;

    [Header("On-screen texts (editable for language)")]
    [TextArea] public string testoPreparati = "Preparati: mettiti in posizione di guardia";
    [TextArea] public string testoGuardia = "Mettiti in guardia e resta fermo";
    [TextArea] public string testoPreparatiEstensione = "Preparati a estenderti";
    [TextArea] public string testoTornaGuardia = "Torna in guardia";
    [TextArea] public string testoAvanti = "Estenditi in AVANTI piu' che puoi e mantieni la posizione";
    [TextArea] public string testoQuarta = "Estenditi in ALTO a SINISTRA e mantieni la posizione";
    [TextArea] public string testoSesta = "Estenditi in ALTO a DESTRA e mantieni la posizione";
    [TextArea] public string testoOttava = "Estenditi in BASSO a DESTRA e mantieni la posizione";
    [TextArea] public string testoSettima = "Estenditi in BASSO a SINISTRA e mantieni la posizione";
    [TextArea] public string testoSchivata = "Portati INDIETRO col BUSTO e mantieni la posizione";
    [TextArea] public string testoRegistrato = "Registrato";
    [TextArea] public string testoFine = "Calibrazione completata";

    [Tooltip("Subject selection screen. {0} is replaced with the current ID (e.g. S03).")]
    [TextArea]
    public string testoSoggetto =
        "SUBJECT: {0}\n\nB = next subject\nA = previous subject\n\nTRIGGER = confirm and start";

    [Header("Subject data")]
    [Tooltip("Valore di partenza al primo avvio dell'app. Durante la sessione l'ID si sceglie " +
             "nel visore all'inizio della calibrazione, non da qui.")]
    public string subjectId = "S01";
    [Tooltip("Mostra l'ID soggetto in tutte le schermate: utile per accorgersi subito " +
             "se si e' dimenticato di cambiarlo fra un partecipante e l'altro.")]
    public bool showSubjectInText = true;

    [Header("Subject selection buttons (right controller)")]
    [Tooltip("Next subject - B on the right controller")]
    public OVRInput.Button nextSubjectButton = OVRInput.Button.Two;      // B (right)
    [Tooltip("Previous subject - A on the right controller")]
    public OVRInput.Button prevSubjectButton = OVRInput.Button.One;      // A (right)
    [Tooltip("Confirm the subject and start the calibration - right index trigger")]
    public OVRInput.Button confirmSubjectButton = OVRInput.Button.PrimaryIndexTrigger;

    [Header("Hold parameters")]
    public float holdRadius = 0.02f;
    public float holdDuration = 1.5f;
    [Tooltip("Minimum hand distance from the guard to accept a recording (meters)")]
    public float minReachDistance = 0.20f;
    [Tooltip("Minimum head backward movement to accept the dodge (meters)")]
    public float minBackwardLean = 0.05f;
    public int repsPerDirection = 3;

    [Header("Restart (test)")]
    public OVRInput.Button restartButton = OVRInput.Button.One;

    // Sequence of directions
    private class Step
    {
        public FencingDirection dir;
        public string text;
        public Vector3 aim;
        public bool showArrow;
        public bool placement;
        public bool useHead;
    }
    private List<Step> sequence;
    private int currentStepIndex;

    // Internal state
    private enum Phase { SubjectSelect, Prepare, WaitGuard, RepCountdown, WaitExtension, Finished }
    private Phase phase;

    private CalibrationProfile profile;
    private bool guardCaptured;

    private float countdownTimer;
    private string countdownLabel = "";

    private float holdTimer;
    private Vector3 holdAnchorW;
    private Vector3 sumHand, sumTip, sumHead;
    private int sampleCount;

    private DirectionMeasurement currentDir;
    private int currentRep;
    private string currentInstruction = "";
    private Vector3 currentAimLocal = Vector3.forward;
    private bool currentUsesHead = false;

    private GameObject arrowObj;

    void Start()
    {
        if (!ReferencesValid()) return;

        SubjectSession.InitializeOnce(subjectId);

        BuildArrow();
        BuildSequence();
        RestartCalibration();

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayCalibrationMusic();
        }
    }

    private void BuildSequence()
    {
        sequence = new List<Step>
        {
            new Step { dir = FencingDirection.ForwardCentral, text = testoAvanti,   aim = new Vector3( 0,  0.5f, 1), showArrow = true,  placement = true,  useHead = false },
            new Step { dir = FencingDirection.HighInside,     text = testoQuarta,   aim = new Vector3(-1,  1, 0), showArrow = true,  placement = true,  useHead = false },
            new Step { dir = FencingDirection.HighOutside,    text = testoSesta,    aim = new Vector3( 1,  1, 0), showArrow = true,  placement = true,  useHead = false },
            new Step { dir = FencingDirection.LowOutside,     text = testoOttava,   aim = new Vector3( 1, -1, 0), showArrow = true,  placement = true,  useHead = false },
            new Step { dir = FencingDirection.LowInside,      text = testoSettima,  aim = new Vector3(-1, -1, 0), showArrow = true,  placement = true,  useHead = false },
            new Step { dir = FencingDirection.BackwardLean,   text = testoSchivata, aim = new Vector3( 0,  0,-1), showArrow = false, placement = false, useHead = true  },
        };
    }

    public void RestartCalibration()
    {
        profile = new CalibrationProfile();
        profile.subjectId = SubjectSession.SubjectId;

        guardCaptured = false;
        currentStepIndex = 0;
        phase = Phase.SubjectSelect;
        countdownTimer = prepareSeconds;

        ShowArrow(false);
        ShowSubjectPrompt();
    }

    void Update()
    {
        if (profile == null) return;

        if (phase != Phase.SubjectSelect && OVRInput.GetDown(restartButton))
        {
            RestartCalibration();
            return;
        }

        switch (phase)
        {
            case Phase.Finished: break;
            case Phase.SubjectSelect: UpdateSubjectSelect(); break;
            case Phase.Prepare: UpdatePrepare(); break;
            case Phase.RepCountdown: UpdateRepCountdown(); break;
            case Phase.WaitGuard:
            case Phase.WaitExtension: DetectHold(); break;
        }
    }

    // Subject selection
    private void ShowSubjectPrompt()
    {
        SetText(string.Format(testoSoggetto, SubjectSession.SubjectId));
    }

    private void UpdateSubjectSelect()
    {
        if (OVRInput.GetDown(nextSubjectButton))
        {
            SubjectSession.Next();
            ShowSubjectPrompt();
            return;
        }

        if (OVRInput.GetDown(prevSubjectButton))
        {
            SubjectSession.Previous();
            ShowSubjectPrompt();
            return;
        }

        if (OVRInput.GetDown(confirmSubjectButton))
        {
            profile.subjectId = SubjectSession.SubjectId;
            Debug.Log("[Calibration] Subject confirmed: " + profile.subjectId);

            phase = Phase.Prepare;
            countdownTimer = prepareSeconds;
            SetText(testoPreparati + "\n" + Mathf.CeilToInt(countdownTimer));
        }
    }

    // Preparation -> guard
    private void UpdatePrepare()
    {
        countdownTimer -= Time.deltaTime;
        if (countdownTimer <= 0f) { BeginWaitGuard(); return; }
        SetText(testoPreparati + "\n" + Mathf.CeilToInt(countdownTimer));
    }

    private void BeginWaitGuard()
    {
        phase = Phase.WaitGuard;
        currentUsesHead = false;
        ResetHold();
        ShowArrow(false);
        SetText(testoGuardia);
    }

    // Countdown before each extension
    private void BeginRepCountdown()
    {
        phase = Phase.RepCountdown;
        countdownTimer = repCountdownSeconds;
        countdownLabel = (currentRep == 0) ? testoPreparatiEstensione : testoTornaGuardia;
        SetText(countdownLabel + "\n" + Mathf.CeilToInt(countdownTimer));
    }

    private void UpdateRepCountdown()
    {
        countdownTimer -= Time.deltaTime;
        if (countdownTimer <= 0f) { BeginExtension(); return; }
        SetText(countdownLabel + "\n" + Mathf.CeilToInt(countdownTimer));
    }

    private void BeginExtension()
    {
        phase = Phase.WaitExtension;
        ResetHold();
        SetText(currentInstruction);
    }

    // HOLD detection
    private void DetectHold()
    {
        Vector3 trackW = currentUsesHead ? head.position : hand.position;

        if (Vector3.Distance(trackW, holdAnchorW) < holdRadius)
        {
            holdTimer += Time.deltaTime;
            sumHand += hand.position;
            sumTip += swordTip.position;
            sumHead += head.position;
            sampleCount++;
        }
        else
        {
            holdAnchorW = trackW;
            holdTimer = 0f;
            sumHand = sumTip = sumHead = Vector3.zero;
            sampleCount = 0;
        }

        if (holdTimer >= holdDuration && sampleCount > 0)
            OnHoldConfirmed(sumHand / sampleCount, sumTip / sampleCount, sumHead / sampleCount);
    }

    private void OnHoldConfirmed(Vector3 avgHandW, Vector3 avgTipW, Vector3 avgHeadW)
    {
        if (phase == Phase.WaitGuard)
        {
            CaptureGuard();
            StartStep(0);
            return;
        }

        if (phase == Phase.WaitExtension)
        {
            bool valid;
            if (currentUsesHead)
            {
                Vector3 headLocal = ToReferenceLocal(avgHeadW);
                valid = (-headLocal.z) >= minBackwardLean;
            }
            else
            {
                float ext = Vector3.Distance(avgHandW, profile.referenceHandPosition);
                valid = ext >= minReachDistance;
            }
            if (!valid) { ResetHold(); return; }

            CalibrationSample s = new CalibrationSample();
            s.handLocal = ToReferenceLocal(avgHandW);
            s.tipLocal = ToReferenceLocal(avgTipW);
            s.headLocal = ToReferenceLocal(avgHeadW);
            s.tSeconds = Time.time;
            currentDir.repetitions.Add(s);
            currentRep++;

            Debug.Log(string.Format("[Calibration] {0} — Rep {1}/{2} — tip: {3}  hand: {4}  head: {5}",
                currentDir.direction, currentRep, repsPerDirection,
                F(s.tipLocal), F(s.handLocal), F(s.headLocal)));

            SetText(testoRegistrato + " (" + currentRep + "/" + repsPerDirection + ")");

            if (currentRep >= repsPerDirection) { NextStep(); return; }
            BeginRepCountdown();
        }
    }

    // Advancing between directions
    private void StartStep(int index)
    {
        currentStepIndex = index;
        Step st = sequence[index];

        currentRep = 0;
        currentInstruction = st.text;
        currentAimLocal = st.aim;
        currentUsesHead = st.useHead;

        currentDir = new DirectionMeasurement();
        currentDir.direction = st.dir;
        currentDir.usedForPlacement = st.placement;
        profile.directions.Add(currentDir);

        ShowArrow(st.showArrow);
        BeginRepCountdown();
    }

    private void NextStep()
    {
        int next = currentStepIndex + 1;
        if (next >= sequence.Count) { Finish(); return; }
        StartStep(next);
    }

    private void Finish()
    {
        phase = Phase.Finished;
        ShowArrow(false);

        profile.ComputeMedians();
        CalibrationProfileStore.Save(profile);

        string summary = "[Calibration] COMPLETED ✔  (subject " + profile.subjectId + ")\n";
        foreach (var d in profile.directions)
        {
            if (d.usedForPlacement)
                summary += string.Format("{0}: tip reach {1:0.000} m  |  hand {2:0.000} m  (placement)\n",
                    d.direction, d.tipReachMagnitude, d.handReachMagnitude);
            else
                summary += string.Format("{0}: head backward movement {1:0.000} m  (metric only)\n",
                    d.direction, -d.headReachMedianLocal.z);
        }
        summary += "Saved in: " + CalibrationProfileStore.FullPath();
        Debug.Log(summary);

        SetText(testoFine);
    }

    // Guard
    public void CaptureGuard()
    {
        profile.referenceHeadPosition = head.position;
        profile.referenceHandPosition = hand.position;
        profile.referenceTipPosition = swordTip.position;

        Vector3 fwd = head.forward;
        fwd.y = 0f;
        if (fwd.sqrMagnitude < 1e-6f) fwd = Vector3.forward;
        fwd.Normalize();
        profile.referenceHeadRotation = Quaternion.LookRotation(fwd, Vector3.up);

        guardCaptured = true;
        Debug.Log("[Calibration] Guard captured.");
    }

    public Vector3 ToReferenceLocal(Vector3 worldPoint)
    {
        if (!guardCaptured) return Vector3.zero;
        return Quaternion.Inverse(profile.referenceHeadRotation)
               * (worldPoint - profile.referenceHeadPosition);
    }

    // 3D arrow 
    private void BuildArrow()
    {
        arrowObj = new GameObject("CalibArrow");
        arrowObj.transform.SetParent(transform, false);

        MeshFilter mf = arrowObj.AddComponent<MeshFilter>();
        mf.mesh = BuildArrowMesh();

        MeshRenderer mr = arrowObj.AddComponent<MeshRenderer>();
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        mr.receiveShadows = false;

        Material mat = arrowMaterial;
        if (mat == null)
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Unlit");
            if (sh == null) sh = Shader.Find("Unlit/Color");
            if (sh == null) sh = Shader.Find("Sprites/Default");
            mat = new Material(sh);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", arrowColor);
            else mat.color = arrowColor;
        }
        mr.sharedMaterial = mat;

        arrowObj.SetActive(false);
    }

    private Mesh BuildArrowMesh()
    {
        float shaftLen = 0.20f, shaftR = 0.02f;
        float headLen = 0.13f, headR = 0.055f;
        int seg = 16;

        List<Vector3> v = new List<Vector3>();
        List<int> t = new List<int>();

        float z0 = 0f, z1 = shaftLen, r = shaftR;
        int b = v.Count;
        v.Add(new Vector3(-r, -r, z0)); v.Add(new Vector3(r, -r, z0));
        v.Add(new Vector3(r, r, z0)); v.Add(new Vector3(-r, r, z0));
        v.Add(new Vector3(-r, -r, z1)); v.Add(new Vector3(r, -r, z1));
        v.Add(new Vector3(r, r, z1)); v.Add(new Vector3(-r, r, z1));
        int[] box = { 0,2,1, 0,3,2,  4,5,6, 4,6,7,  0,1,5, 0,5,4,
                      2,3,7, 2,7,6,  1,2,6, 1,6,5,  3,0,4, 3,4,7 };
        foreach (int i in box) t.Add(b + i);

        float zb = shaftLen, za = shaftLen + headLen;
        int apex = v.Count; v.Add(new Vector3(0, 0, za));
        int baseC = v.Count; v.Add(new Vector3(0, 0, zb));
        int ring = v.Count;
        for (int i = 0; i < seg; i++)
        {
            float a = (float)i / seg * Mathf.PI * 2f;
            v.Add(new Vector3(Mathf.Cos(a) * headR, Mathf.Sin(a) * headR, zb));
        }
        for (int i = 0; i < seg; i++)
        {
            int cur = ring + i;
            int nxt = ring + (i + 1) % seg;
            t.Add(apex); t.Add(cur); t.Add(nxt);
            t.Add(baseC); t.Add(nxt); t.Add(cur);
        }

        Mesh m = new Mesh();
        m.SetVertices(v);
        m.SetTriangles(t, 0);
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }

    private void ShowArrow(bool show)
    {
        if (arrowObj == null) return;
        arrowObj.SetActive(show);
        if (!show || !guardCaptured) return;

        Quaternion grot = profile.referenceHeadRotation;
        Vector3 gpos = profile.referenceHeadPosition;
        Vector3 aimWorld = grot * currentAimLocal.normalized;

        arrowObj.transform.position = gpos + grot * new Vector3(0f, -0.45f, arrowDistance);
        arrowObj.transform.rotation = Quaternion.LookRotation(aimWorld, Vector3.up);
        arrowObj.transform.localScale = Vector3.one * arrowScale;
    }

    // Utility
    private void ResetHold()
    {
        holdTimer = 0f;
        holdAnchorW = currentUsesHead ? head.position : hand.position;
        sumHand = sumTip = sumHead = Vector3.zero;
        sampleCount = 0;
    }

    private void SetText(string t)
    {
        if (istruzioniText == null) return;

        // During the whole calibration keep the active subject visible, so the
        // operator notices immediately if it was not changed between participants.
        if (showSubjectInText && phase != Phase.SubjectSelect)
            istruzioniText.text = "[" + SubjectSession.SubjectId + "]   " + t;
        else
            istruzioniText.text = t;
    }

    private bool ReferencesValid()
    {
        if (head == null || hand == null || swordTip == null)
        {
            Debug.LogError("[Calibration] Missing references: assign Head, Hand, Sword Tip in the Inspector.");
            return false;
        }
        if (istruzioniText == null)
            Debug.LogWarning("[Calibration] IstruzioniText not assigned (the flow works anyway).");
        return true;
    }

    private static string F(Vector3 v)
    {
        return string.Format("({0:0.000}, {1:0.000}, {2:0.000})", v.x, v.y, v.z);
    }

    void OnDrawGizmos()
    {
        if (!Application.isPlaying || !guardCaptured || profile == null) return;

        Gizmos.color = Color.cyan; Gizmos.DrawSphere(profile.referenceHeadPosition, 0.03f);
        Gizmos.color = Color.yellow; Gizmos.DrawSphere(profile.referenceHandPosition, 0.025f);
        Gizmos.color = Color.red; Gizmos.DrawSphere(profile.referenceTipPosition, 0.025f);
    }
}