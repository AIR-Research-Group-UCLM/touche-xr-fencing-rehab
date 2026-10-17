using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class GhostFrame
{
    public float timeOffset;
    public Vector3 headPosition;
    public Quaternion headRotation;
    public Vector3 handPosition;
    public Quaternion handRotation;
}

[System.Serializable]
public class GhostRecording
{
    public string recordName;
    public float totalDuration;
    public List<GhostFrame> frames = new List<GhostFrame>();
}
