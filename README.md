# Touché: Adapted Fencing Serious Game in VR/MR

[![DOI](https://zenodo.org/badge/DOI/10.5281/zenodo.24832813.svg)](https://doi.org/10.5281/zenodo.24832813)

Immersive Virtual Reality (VR) and Mixed Reality (MR) serious game based on adaptive fencing for upper-limb and trunk neurorehabilitation, developed in Unity for standalone **Meta Quest 3** headsets.

This project is part of the Bachelor Dissertation *"Design and development of a serious virtual reality fencing game for upper limb rehabilitation with a web-based data analysis system"* (Escuela Superior de Informática, Universidad de Castilla-La Mancha, 2026).

> **Kinematic Analysis Dashboard (included in `dashboard/`)**
> The session telemetry (`.csv`) exported by this application is analyzed locally in the companion web platform:
> **[Fencing Rehab Web Dashboard](dashboard/)**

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
2. Open the **[Fencing Rehab Web Dashboard](dashboard/)** and drag and drop the files for local, GDPR-compliant kinematic analysis.

---

## Repository Structure

This repository brings together everything needed to use, inspect and reproduce the Touché system:

```text
touche-xr-fencing-rehab/
├── Assets/, ProjectSettings/        # Unity project of the VR/MR serious game (Meta Quest 3)
├── dashboard/                       # Web dashboard for local kinematic analysis
│   └── experimentation/             # Pilot study dataset (CC BY 4.0)
│       ├── game_sessions/S02…S22/   # 66 kinematic CSV files (30 Hz)
│       └── questionnaires/          # VRSQ, SEQ and SUS responses (.xlsx)
├── LICENSE                          # MIT (source code)
└── .zenodo.json                     # Zenodo archiving metadata
```

The web dashboard was originally developed in [carloosnaranjo/TFG_Dashboard-Carlos-Naranjo-Calderon](https://github.com/carloosnaranjo/TFG_Dashboard-Carlos-Naranjo-Calderon) and has been merged here (with its full commit history) so that the game, the analysis tool and the data are archived together. See `dashboard/README.md` for installation and usage.

---

## Pilot Study Dataset

`dashboard/experimentation/` contains the pseudonymized data of the pilot study:

- **Participants (N = 11, codes S02–S22):** 5 healthy subjects, 4 patients with shoulder musculoskeletal injuries, 1 wheelchair user with spinal cord injury and 1 participant with stroke sequelae.
- **Protocol:** counterbalanced VR/MR crossover. Each participant played Balloons, Rings and Ring Catch (60 s each) in both modalities, at an individually assigned difficulty level.
- **Kinematics:** 66 CSV files (11 participants × 3 minigames × 2 modalities, more than 95,000 frames) with head and hand position and orientation at 30 Hz plus game events. File names follow `Kinematics_{Subject}_{Minigame}_{Difficulty}_{Hand}_{VR|MR}.csv`.
- **Questionnaires:** VRSQ (cybersickness, answered after each modality; the *exposure order* column indicates which modality was played first), SEQ (suitability for virtual rehabilitation) and SUS (dashboard usability, answered by one physiotherapist, coded T01).

To protect participants' privacy, the files contain no names, diagnoses or session dates and times. The dataset is released under **CC BY 4.0** (see `dashboard/experimentation/LICENSE.md`).

---

## How to Cite

If you use this software or the dataset, please cite the Zenodo record (this DOI always resolves to the latest version):

> Naranjo Calderón, C., Albusac, J., & Herrera, V. (2026). *Touché: Adapted Fencing Serious Game in Virtual and Mixed Reality for Upper Limb Rehabilitation*. Zenodo. https://doi.org/10.5281/zenodo.24832813

---

## License

- Source code (game and dashboard): **MIT** (`LICENSE`).
- Pilot study dataset: **CC BY 4.0** (`dashboard/experimentation/LICENSE.md`).

---

## Authors & Collaboration

- **Author:** Carlos Naranjo Calderón
- **Supervisors:** Javier Alonso Albusac Jiménez & Vanesa Herrera Tirado
- **Institutions:** School of Computer Science (ESI) — Universidad de Castilla-La Mancha (UCLM), in collaboration with the Department of Bioengineering and Robotics (University of Genoa), Ciudad Real Fencing School, Hospital General Universitario de Ciudad Real (HGUCR), and Hospital Nacional de Parapléjicos de Toledo (HNPT).
