using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MRManager : MonoBehaviour
{
    public static MRManager instance;
    
    [Header("References")]
    public OVRPassthroughLayer passthroughLayer;
    public Camera mainCamera; 

    [Header("Virtual environment objects")]
    [Tooltip("Objects to HIDE when MR is active")]
    public List<GameObject> environmentObjects = new List<GameObject>();

    [Header("Editor test")]
    [Tooltip("Editor only: force MR ON ignoring the menu choice.")]
    public bool forceMROnInEditor = false;

    private bool isMREnabled = false;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }
    
    void Start()
    {
        if (mainCamera == null)
        {
            GameObject g = GameObject.Find("CenterEyeAnchor");
            if (g != null) mainCamera = g.GetComponent<Camera>();
            if (mainCamera == null) mainCamera = Camera.main;
        }

        isMREnabled = MRSession.MREnabled;
#if UNITY_EDITOR
        if (forceMROnInEditor) isMREnabled = true;
#endif

        if (mainCamera != null)
        {
            if (isMREnabled)
            {
                mainCamera.clearFlags = CameraClearFlags.SolidColor;
                mainCamera.backgroundColor = new Color(0, 0, 0, 0);
            }
            else
            {
                mainCamera.clearFlags = CameraClearFlags.Skybox;
            }
        }
        
        SetEnvironmentVisible(!isMREnabled);
        
        StartCoroutine(InitializePassthroughOnStart());
    }

    private IEnumerator InitializePassthroughOnStart()
    {
        yield return null; 
        
        if (passthroughLayer != null)
        {
            passthroughLayer.hidden = !isMREnabled;
        }
        
        if (OVRManager.instance != null)
        {
            OVRManager.instance.isInsightPassthroughEnabled = isMREnabled;
        }
    }

    public void ToggleMR()
    {
        isMREnabled = !isMREnabled;
        MRSession.SetMR(isMREnabled);
        
        if (OVRManager.instance != null)
        {
            OVRManager.instance.isInsightPassthroughEnabled = isMREnabled;
        }

        if (passthroughLayer != null)
        {
            passthroughLayer.hidden = !isMREnabled;
        }

        if (isMREnabled)
        {
            mainCamera.clearFlags = CameraClearFlags.SolidColor;
            mainCamera.backgroundColor = new Color(0, 0, 0, 0);
        }
        else
        {
            mainCamera.clearFlags = CameraClearFlags.Skybox;
        }

        SetEnvironmentVisible(!isMREnabled);
    }

    private void SetEnvironmentVisible(bool visible)
    {
        foreach (GameObject go in environmentObjects)
        {
            if (go != null) go.SetActive(visible);
        }
    }
}