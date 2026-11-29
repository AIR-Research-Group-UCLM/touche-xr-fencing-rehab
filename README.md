# Fencing Rehab. VR/MR Serious Game

Immersive Virtual Reality (VR) and Mixed Reality (MR) serious game based on adaptive fencing for upper-limb and trunk neurorehabilitation, developed in Unity for standalone **Meta Quest 3** headsets.

This project is part of the Bachelor Dissertation *"Design and development of a serious virtual reality fencing game for upper limb rehabilitation with a web-based data analysis system"* (Escuela Superior de Informática, Universidad de Castilla-La Mancha, 2026).

> **Related Repository — Kinematic Analysis Dashboard**
> The session telemetry (`.csv`) exported by this application is analyzed locally in the companion web platform:
> **[Fencing Rehab Web Dashboard](https://github.com/carloosnaranjo/TFG_Dashboard-Carlos-Naranjo-Calderon)**

> **Demo Video**
> A full walkthrough of the game mechanics and features is available on YouTube: [https://youtu.be/tJ-ksQkPziI](https://youtu.be/tJ-ksQkPziI)

---

## Key Features

- **Passthrough Support:** Toggle seamlessly between a virtual fencing gym and full-color stereoscopic passthrough so patients can see their wheelchair, room, and therapist to minimize cybersickness and disorientation.
- **Button-Free Spatial UI:** Floating 3D menus operated directly with the virtual sword, removing the need to press controller buttons for patients with fine-motor impairments.
- **Personalized ROM Calibration:** Captures the patient's comfortable guard position and active Range of Movement (ROM) across six biomechanical directions (frontal thrust, Quarte, Sixte, Septime, Octave, and backward trunk lean). Uses component-wise medians to filter spasms/outliers and dynamically adapts target placement and reload thresholds.
- **Bimanual Support & Therapist Control:** Full left/right-hand switching. The therapist can use the unused controller to select the patient ID (`A`/`X` and `B`/`Y`), start calibration (trigger), or abort any session safely (hold `B`/`Y` for 2 s).
- **Adaptive Difficulty System:** Three parameterized difficulty levels (`Easy`, `Medium`, `High`) scaling spawn interval, target speed/dispersion, calibrated ROM percentage, and target score across 60-second sessions.
- **Multisensory Feedback:** Event-specific haptic profiles, localized 3D collision audio, speed-filtered blade whooshes, and context-adaptive background music.
- **Decoupled 30 Hz Kinematic Telemetry:** Lightweight CSV logging with zero impact on the 72 FPS rendering target.

---

## Therapeutic Minigames

| Minigame             | Motor & Cognitive Focus                                                                                  | Calibration Used                                         |
| :------------------- | :------------------------------------------------------------------------------------------------------- | :------------------------------------------------------- |
| **Balloons**   | Linear frontal thrust, elbow extension, and active elbow flexion reload to guard                         | Frontal reach (`Z`) & `guardHandDistance`            |
| **Rings**      | Coronal-plane reach, shoulder abduction/adduction, and spatial precision                                 | Four-quadrant coronal envelope (`X`, `Y`)            |
| **Ring Catch** | Hand-eye coordination, parabolic trajectory estimation, and dynamic reaction time                        | Modulated via spawn rate & lateral dispersion            |
| **Training**   | Defensive parrying, visual-motor anticipation, and axial trunk dodge against therapist-recorded attacks | Therapist-recorded (`GhostRecorder` / `GhostPlayer`) |

---

## Tech Stack & Requirements

- **Hardware:** Meta Quest 3 (compatible with Meta Quest 2 and Meta Quest 3S)
- **Engine:** Unity 3D
- **Language:** C#
- **XR SDK:** Meta XR All-in-One SDK
- **Build Target:** Android

---

## Precompiled APK (Tested on Meta Quest 3)

A ready-to-install `.apk` build for standalone Meta Quest 3 headsets is available in the [**Releases**](../../releases) section of this repository.

To install it on the headset (with Developer Mode enabled):

1. Download the latest `.apk` from [Releases](../../releases).
2. Connect the Meta Quest 3 via USB-C and install the package using **Meta Quest Developer Hub**, **SideQuest**, or via ADB:
   ```bash
   adb install -r FencingRehab.apk
   ```
3. Execute the app from the **Unknown Sources** section in the headset's App Library.

---

## Getting Started

1. Clone this repository and open the project folder with **Unity Hub** using the locked Unity version specified in `ProjectSettings/ProjectVersion.txt`.
2. Ensure the **Android Build Support** module (SDK, NDK, OpenJDK) is installed in Unity.
3. Connect a Meta Quest 3 headset via USB-C:
   - **Quick testing:** Use **Meta Quest Link** to run scenes directly from the Unity Editor.
   - **Standalone deployment:** Go to `File > Build Settings`, switch platform to **Android**, and click **Build and Run**.

---

## Telemetry Output & Dashboard Integration

During each session, the headset writes structured files to local storage:

```text
/sdcard/Android/data/<package_name>/files/Records/
├── Calibration/
│   ├── calibration_profile.json
│   └── calibration_{SubjectID}_{Timestamp}.json
├── Ghosts/
│   └── GhostRecord_{Timestamp}.json
└── Minigames/
    └── <GameName>/<Difficulty>/
        └── Kinematics_{SubjectID}_{Minigame}_{Difficulty}_{DominantHand}_{Timestamp}.csv
```

To inspect and evaluate recorded sessions:

1. Extract the `.csv` files from the headset via USB.
2. Open the **[Fencing Rehab Web Dashboard](https://github.com/carloosnaranjo/TFG_Dashboard-Carlos-Naranjo-Calderon)** and drag and drop the files for local, GDPR-compliant kinematic analysis.

---

## Authors & Collaboration

- **Author:** Carlos Naranjo Calderón
- **Supervisors:** Javier Alonso Albusac Jiménez & Vanesa Herrera Tirado
- **Institutions:** School of Computer Science (ESI) — Universidad de Castilla-La Mancha (UCLM), in collaboration with the Department of Bioengineering and Robotics (University of Genoa), Ciudad Real Fencing School, Hospital General Universitario de Ciudad Real (HGUCR), and Hospital Nacional de Parapléjicos de Toledo (HNPT).
