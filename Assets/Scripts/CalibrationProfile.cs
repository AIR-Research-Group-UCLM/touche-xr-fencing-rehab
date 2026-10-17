using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The measured fencing directions.
// The first 5 ("active") drive the placement of opponent/targets.
// The last one (dodge) is ONLY a clinical metric, it places nothing.
[Serializable]
public enum FencingDirection
{
    ForwardCentral = 0, // Forward central -> engagement distance / lunge
    HighInside = 1, // Quarte (4)      -> high inside
    HighOutside = 2, // Sixte (6)       -> high outside
    LowInside = 3, // Septime (7)     -> low inside
    LowOutside = 4, // Octave (8)      -> low outside
    BackwardLean = 5  // Dodge           -> ONLY trunk-control metric
}

// A single repetition of a direction.
// It's the REPRESENTATIVE value of the held pose (already averaged
// over the "hold" window by the calibration flow), not the raw
// frame-by-frame stream.
[Serializable]
public class CalibrationSample
{
    public Vector3 handLocal; // hand (controller) relative to the head-in-guard -> body metric / ROM
    public Vector3 tipLocal;  // blade tip relative to the head-in-guard         -> task metric / placement
    public Vector3 headLocal; // head relative to the head-in-guard -> torso lean (metric; key for the dodge)
    public float tSeconds;  // instant of the session when it was recorded (for the data)
}

// All repetitions of ONE direction + the computed results.
[Serializable]
public class DirectionMeasurement
{
    public FencingDirection direction;
    public bool usedForPlacement;                 // true for the 5 lines, false for the dodge
    public List<CalibrationSample> repetitions = new List<CalibrationSample>();

    // Results computed by ComputeMedians()
    public Vector3 handReachMedianLocal;          // median hand position  (use: analysis / ROM)
    public Vector3 tipReachMedianLocal;           // median tip position   (use: placement)
    public Vector3 headReachMedianLocal;          // median head position  (use: torso lean / dodge)
    public float handReachMagnitude;            // scalar distance of the hand from the head-in-guard
    public float tipReachMagnitude;             // scalar distance of the tip from the head-in-guard
    public float headReachMagnitude;            // scalar distance of the head from the head-in-guard
    public int repetitionCount;               // how many repetitions contributed
}

[Serializable]
public class CalibrationProfile
{
    // Metadata
    public int schemaVersion = 1;              // format version (for future compatibility)
    public string subjectId = "";                 // subject identifier
    public string dateTimeIso = "";               // when the calibration was done
    public string appVersion = "";                // app build version
    public string units = "meters";

    // Reference pose (guard), captured at scene start in WORLD coordinates
    public Vector3 referenceHeadPosition;
    public Quaternion referenceHeadRotation;
    public Vector3 referenceHandPosition;
    public Vector3 referenceTipPosition;

    // The measurements, one per direction
    public List<DirectionMeasurement> directions = new List<DirectionMeasurement>();

    // Computing the results: called by the calibration flow
    // after collecting all the repetitions.
    // Uses the MEDIAN (robust to one overshoot out of 3 repetitions),
    // component by component, both for the hand and for the tip.
    public void ComputeMedians()
    {
        foreach (var d in directions)
        {
            d.repetitionCount = d.repetitions.Count;

            var handPts = d.repetitions.Select(r => r.handLocal).ToList();
            var tipPts = d.repetitions.Select(r => r.tipLocal).ToList();
            var headPts = d.repetitions.Select(r => r.headLocal).ToList();

            d.handReachMedianLocal = ComponentWiseMedian(handPts);
            d.tipReachMedianLocal = ComponentWiseMedian(tipPts);
            d.headReachMedianLocal = ComponentWiseMedian(headPts);

            d.handReachMagnitude = d.handReachMedianLocal.magnitude;
            d.tipReachMagnitude = d.tipReachMedianLocal.magnitude;
            d.headReachMagnitude = d.headReachMedianLocal.magnitude;
        }
    }

    // Convenient access to a direction's measurement (null if missing).
    public DirectionMeasurement Get(FencingDirection dir)
    {
        return directions.FirstOrDefault(d => d.direction == dir);
    }

    // The key number for placement: forward reach of the TIP.
    public float ForwardTipReach()
    {
        var fwd = Get(FencingDirection.ForwardCentral);
        return fwd != null ? fwd.tipReachMagnitude : 0f;
    }

    // Statistical helpers
    public static Vector3 ComponentWiseMedian(List<Vector3> points)
    {
        if (points == null || points.Count == 0) return Vector3.zero;
        float mx = Median(points.Select(p => p.x).ToList());
        float my = Median(points.Select(p => p.y).ToList());
        float mz = Median(points.Select(p => p.z).ToList());
        return new Vector3(mx, my, mz);
    }

    private static float Median(List<float> values)
    {
        if (values == null || values.Count == 0) return 0f;
        values.Sort();
        int n = values.Count;
        if (n % 2 == 1) return values[n / 2];
        return 0.5f * (values[n / 2 - 1] + values[n / 2]);
    }
}
