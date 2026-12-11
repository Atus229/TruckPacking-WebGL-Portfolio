# Mini Moving

A 2D spatial cargo-packing and time-budget economy simulation built in Unity 6 (C#, 2D URP).

![Unity](https://img.shields.io/badge/Unity-6000.3.23f1-000000?logo=unity)
![C#](https://img.shields.io/badge/Language-C%23-239120?logo=csharp)
![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20WebGL-blue)

![Main Menu and Job Board](docs/screenshot1.png)
<!-- Capture: PackingScene showing the Job Board UI with customer orders and remaining day time budget -->

![Gameplay Packing Demo](docs/gameplay.gif)
<!-- Capture: Dragging and rotating (R) polyomino items onto the truck grid with green/red placement previews and TimeGaugeUI updating -->

## Overview

Mini Moving puts players in charge of a small moving business across a 7-day campaign with a $5,000 earnings target. For each contract, players select jobs from a daily board, pack polyomino-shaped furniture onto an upgradable 2D truck grid, and balance total item handling time against a target `[Tmin, Tmax]` window rather than racing a real-time countdown clock.

## Features

- **2D Polyomino Grid Packing**: Drag-and-drop placement onto a `4x4` truck bed with real-time valid (green) and invalid (red) cell previews, 90-degree rotation, and return-to-tray fallback on invalid drops.
- **Two-Layer Time-Budget Economy**: Each day provides a fixed time budget (`180s` base, configurable per `DayData`) while each job evaluates total packed `HandlingTime` against `[Tmin, Tmax]`, deducting 1 star per `5s` overdue (`K = 5`, minimum 1 star).
- **Daily Job Board & Special Conditions**: Accordion job cards lock automatically when remaining day time is below `TimeMin` or reputation stars are below `RequiredStars`, and orders can enforce minimum gold (`RequiredMinGold`) or mandatory items (`RequiredItem`).
- **End-of-Day Summary & Revenue Chart**: Tracks daily jobs completed, revenue, average rating, a scrollable multi-day history table, a procedurally generated bar chart, and Day 7 victory/defeat evaluation (`$5000` goal).
- **Upgrade Shop**: Spend earned gold between days to expand daily work hours (`DayTimeBudget`) and truck cargo grid dimensions (`VehicleCapacity` from `4x4` up to `8x8`).
- **Persistence & Settings**: JSON save/load snapshots with schema validation (active on WebGL via `PlayerPrefs`), persistent audio volume sliders via `PlayerPrefs`, pause menu (`Time.timeScale`), and paginated tutorial modal.
- **Custom Editor Tooling**: CSV importer (`Items.csv`) for batch-generating `ItemData` assets, a 21-job / 7-day balance setup tool, and automated in-Editor runtime test scripts.

## Technical Highlights

- **Event-Driven Decoupling**: A static generic `EventBus` (`Dictionary<Type, Delegate>`) dispatches 12 strongly typed event structs defined in `GameEvent`, decoupling core managers (`DayManager`, `GridManager`, `JobEconomyManager`) from UI panels (`TopBarHUD`, `TimeGaugeUI`, `JobBoardUI`, `ConfirmButtonUI`). Files: `EventBus.cs`, `GameEvent.cs`.
- **Grid Placement & Pivot-Preserving Rotation**: `GridManager` converts pointer coordinates into `ItemData[,]` indices for bounds/overlap checks and auto-scales `GridLayoutGroup` cell sizes when expanding up to `8x8`; `ItemView` rotates the `bool[,]` matrix clockwise and transforms `localPointerOffset` around pivot `(0,0)` so items do not jump away from the cursor mid-drag. Files: `GridManager.cs`, `ItemView.cs`, `ItemData.cs`.
- **Data-Driven `ScriptableObject` Pipeline**: Item shapes (1D serialized `bool[]` mapped to 2D `bool[,]`), order queues, day budgets, and exponential upgrade cost curves (`baseCost * costGrowth^(level - 1)`) are stored in `ScriptableObject` assets. Files: `ItemData.cs`, `JobData.cs`, `DayData.cs`, `UpgradeData.cs`.
- **Transactional Upgrades & Save Validation**: `UpgradeManager.TryPurchaseUpgrade` executes a `Func<int, bool>` persistence delegate and rolls back both gold and upgrade level if saving fails; `SaveLoadManager.ReadSnapshot` validates ranges and `HashSet<int>` ID consistency before restoring state. Files: `UpgradeManager.cs`, `UpgradeShopUI.cs`, `SaveLoadManager.cs`.
- **CSV Content Importer**: `ItemDataImporter` uses a character-level RFC-4180-style state-machine parser (`ReadCsv`) to validate and batch-create `ItemData` assets via `SerializedObject` from `Assets/_Project/Data/Items.csv`. File: `ItemDataImporter.cs`.

## Project Structure

```text
Assets/
├── Resources/                         # Default Resources root
├── Settings/                          # URP 2D renderer, InputSystem_Actions, and Windows build profile
├── TextMesh Pro/                      # TMP package resources, shaders, and default LiberationSans font
└── _Project/
    ├── _Scenes/                       # MainMenu.unity, PackingScene.unity, and TestScenes/
    ├── Animations/                    # Truck illustration AnimatorController and idle clip
    ├── Art/                           # UI panels, tutorial illustrations, item sprites, PatrickHand font
    ├── Audio/                         # BGM and gameplay SFX clips (.ogg / .mp3)
    ├── Data/                          # Items.csv source table for the Editor importer
    ├── Prefabs/                       # Reusable UI and item prefabs (JobBoard, ItemView, MainMenu, Upgrade, DaySummary)
    ├── Resources/                     # ConfirmPopup.prefab loaded on demand by ConfirmPopupUI
    ├── ScriptableObjects/             # ItemData, JobData (Day1-Day7), DayData, and UpgradeData assets
    └── Scripts/
        ├── Core/                      # DayManager, EventBus, GameEvent
        ├── Data/                      # ScriptableObjects and serializable save/history models (PlayerData)
        ├── Editor/                    # ItemDataImporter, GameBalanceSetup, UpgradeDataAssetCreator, SaveLoadChecks
        ├── Managers/                  # GridManager, JobEconomyManager, UpgradeManager, SaveLoadManager, AudioManager
        ├── Tester/                    # Runtime console test runners and Editor-only DevCheatController
        └── Ui/                        # Packing drag-and-drop UI, HUD, JobBoard, DaySummary, UpgradeShop, Popups
```

## Controls

Inputs are implemented with the Unity Input System (`Keyboard.current`) and uGUI `EventSystems` drag/pointer interfaces (`ItemView.cs`, `PausePopupUI.cs`, `TutorialUI.cs`):

- **Left Mouse Drag**: Pick up items from the queue tray, preview valid/invalid cells, place on the truck grid, or rearrange placed items.
- **Mouse Hover**: Display item name, handling time, value, and fragile indicator (`ItemInfoBoxUI.cs`).
- **`R` (while dragging)**: Rotate the held item 90 degrees clockwise (`ItemView.cs`).
- **`Esc`**: Pause/resume gameplay (`PausePopupUI.cs`) or close the tutorial popup (`TutorialUI.cs`).
- **`Left Arrow` / `Right Arrow`**: Navigate pages inside the tutorial popup (`TutorialUI.cs`).
- **`F1`–`F4` (Unity Editor only)**: Toggle debug HUD (`F1`), add `$1000` (`F2`), force-end day (`F3`), max all upgrades (`F4`) (`DevCheatController.cs`, `DayManager.cs`).

## How to Run

### Play Online
https://atus2209.itch.io/mini-moving

### Open in Unity
1. Install **Unity 6000.3.23f1** (with 2D URP support).
2. Clone the repository:
   ```bash
   git clone https://github.com/Atus229/TruckPacking-WebGL-Portfolio.git
   ```
3. Open the project folder in Unity Hub.
4. In the Project window, open `Assets/_Project/_Scenes/MainMenu.unity` (project scenes are located under `Assets/_Project/_Scenes/`, not `Assets/Scenes/`).
5. Press **Play** to start from the main menu, or open `Assets/_Project/_Scenes/PackingScene.unity` directly to test the core loop.

## My Role & Contributions

Developed in a **3-member team** (Tú, Lâm, Phát) over **12 weeks** (`Sep 2026 – Dec 2026`) as **Team Leader & Core Systems Developer**.

### My Contributions (Tú — Team Leader)
- **Event Bus & Core Loop Integration**: Architected the central `EventBus` and `GameEvent` structs (`EventBus.cs`, `GameEvent.cs`), integrated the 7-day progression loop (`DayManager.cs`, `PackingResultCoordinator.cs`), and resolved cross-module Git branches/conflicts.
- **Grid Matrix Refinement & Rotation**: Refined `GridManager` collision, dynamic expansion (`4x4` to `8x8`), and auto-fit layout centering (`GridManager.cs`), plus pivot-preserving 90-degree rotation integration (`ItemView.cs`).
- **System Integration, Balancing & QA**: Built the 21-job / 7-day balance generator (`GameBalanceSetup.cs`), Editor debug cheat HUD (`DevCheatController.cs`), UI navigation/popups (`MainMenuUI.cs`, `PausePopupUI.cs`, `ConfirmPopupUI.cs`, `LoadingScreenUI.cs`), and end-to-end integration testing.

### Team Contributions
- **Lâm — Gameplay Interaction, Job Board & Economy**: Implemented drag-and-drop pointer interaction and tooltips (`ItemView.cs`, `ItemInfoBoxUI.cs`), `JobBoardUI.cs` and `JobCardUI.cs` lock/accordion behavior, `JobEconomyManager.cs`, `TimeGaugeUI.cs`, `TopBarHUD.cs`, `ConfirmButtonUI.cs`, and `TutorialUI.cs`.
- **Phát — Base Grid, Data Pipeline, Upgrades & Result UI**: Built the initial 2D grid coordinates/placement foundation (`WorldToGridPosition`, `CanPlace`), `ItemQueueSpawner.cs`, the upgrade system (`UpgradeData.cs`, `UpgradeManager.cs`, `UpgradeShopUI.cs`, `UpgradeCardUI.cs`, `UpgradeManagerTestRunner.cs`), JSON persistence (`SaveLoadManager.cs`, `PlayerData.cs`), CSV Editor importer (`ItemDataImporter.cs`), `OrderResultUI.cs`, `DaySummaryUI.cs`, and `AudioManager.cs`.

## What I Learned / Future Improvements

- **Desktop Save/Load Restoration**: In `SaveLoadManager.cs`, `WriteSnapshot` and `QuarantineSave` currently implement WebGL `PlayerPrefs` persistence while the non-WebGL `#else` disk-write branches are stubbed out; restoring atomic temp-file writes for Windows/Desktop builds is the top priority.
- **Wiring Remaining Upgrade & Item Mechanics**: `UpgradeManager` defines `HandlingEfficiency` and `LateGraceBuffer` modifiers and `ItemData` includes `IsFragile`, but `JobEconomyManager` and `GridManager` do not yet apply those modifiers or enforce fragile stacking rules during packing.
- **Eliminating Duplicate UI Event Handling**: Both `PackingResultCoordinator` and `OrderResultUI` subscribe to `JobSubmittedEvent`, causing order result population and coin SFX playback to run twice per delivery; consolidating this into a single listener will clean up the UI flow.
- **Automated NUnit Testing**: Migrating the custom `MonoBehaviour` test runners (`UpgradeManagerTestRunner.cs`, `JobEconomyTestRunner.cs`) and Editor checks (`SaveLoadChecks.cs`) to Unity Test Framework (`com.unity.test-framework`) EditMode/PlayMode tests with CI-friendly assertions.

## Credits

- **Unity Packages** (`Packages/manifest.json`): Universal Render Pipeline (`com.unity.render-pipelines.universal`), Unity Input System (`com.unity.inputsystem`), Unity uGUI / TextMeshPro (`com.unity.ugui`), Unity 2D Suite (`com.unity.2d.sprite`, `com.unity.2d.animation`, `com.unity.2d.tilemap`), Unity Test Framework (`com.unity.test-framework`).
- **Fonts**: `PatrickHand-Regular.ttf` (`Assets/_Project/Art/UI/`) and `LiberationSans.ttf` (SIL OFL, `Assets/TextMesh Pro/Fonts/`).
- **Art & Audio**: Custom/AI-assisted UI and item sprites (`Assets/_Project/Art/`); [TODO: Specify audio/art asset sources and licenses for `Assets/_Project/Audio/` and `Assets/_Project/Art/` if third-party].

## Contact

- **GitHub**: [https://github.com/Atus229](https://github.com/Atus229)
- **Email**: tuanhvole989@gmail.com
