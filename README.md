# Mini Moving

A 2D spatial cargo-packing and time-budget economy simulation built in **Unity 6 (C#, 2D URP)**.

![Unity](https://img.shields.io/badge/Unity-6000.3.23f1-000000?logo=unity)
![C#](https://img.shields.io/badge/Language-C%23-239120?logo=csharp)
![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20WebGL-blue)

**[Play Online on itch.io](https://atus2209.itch.io/mini-moving)**

<!-- Thay bằng 1 GIF gameplay 10-15s (kéo thả, nhấn R xoay đồ, bấm xác nhận giao hàng) -->
![Mini Moving Gameplay](docs/gameplay.gif)

| | |
|---|---|
| **Role** | Team Leader & Core Systems Developer |
| **Team** | 3 members (Tú, Lâm, Phát) |
| **Timeline** | 12 weeks (Sep 2026 – Dec 2026) |
| **Tech** | Unity 6 (`6000.3.23f1`), C#, 2D URP, Input System, uGUI/TMP |

---

## Overview

Run a small moving business across a **7-day campaign** with a **$5,000 earnings goal**. Instead of racing a real-time countdown clock, players pick contracts from a daily board, pack polyomino-shaped furniture onto an upgradable truck grid (`4×4` → `8×8`), and balance total item handling time against each order's `[Tmin, Tmax]` window.

## Key Features

| Job Board | Upgrade Shop |
|---|---|
| ![Job Board](docs/job-board.png) | ![Upgrade Shop](docs/upgrade-shop.png) |

- **Polyomino Grid Packing:** Drag-and-drop placement with live valid/invalid cell previews, 90° rotation, and automatic snap-back on invalid drops.
- **Two-Layer Time-Budget Economy:** Manage a fixed daily time budget (`180s` base) while evaluating each delivery's `HandlingTime` against `[Tmin, Tmax]` (`-1 star` per `5s` overdue, min 1 star).
- **Dynamic Job Board & Constraints:** Accordion job cards auto-lock by remaining time or reputation stars, with special conditions (`RequiredMinGold`, `RequiredItem`).
- **Progression & Upgrade Shop:** Between days, invest earnings in expanding daily hours (`DayTimeBudget`) and truck grid capacity (`4×4` up to `8×8`), tracked by a multi-day summary and procedural bar chart.
- **Persistence & Tooling:** JSON save/load with schema validation (WebGL `PlayerPrefs`), persistent audio settings, pause/tutorial modals, and a custom Editor CSV importer (`Items.csv`).

## Engineering Highlights

- **Event-Driven Decoupling (`EventBus.cs`, `GameEvent.cs`):** Replaced direct manager-to-UI references with a lightweight generic `EventBus` dispatching 12 strongly typed event structs, keeping core gameplay (`DayManager`, `GridManager`, `JobEconomyManager`) independent from HUD/UI panels.
- **Pivot-Preserving Rotation & Auto-Scaling Grid (`GridManager.cs`, `ItemView.cs`):** Rotating a polyomino mid-drag transforms `localPointerOffset` around pivot `(0,0)` so furniture stays anchored to the cursor instead of jumping. `GridManager` maps pointer coordinates to `ItemData[,]` and dynamically resizes `GridLayoutGroup` cells as the truck expands up to `8×8`.
- **Transactional Upgrades & Validated Saves (`UpgradeManager.cs`, `SaveLoadManager.cs`):** `TryPurchaseUpgrade` executes a `Func<int, bool>` persistence delegate and rolls back both gold and upgrade level if saving fails. `ReadSnapshot` validates ranges and `HashSet<int>` ID consistency before restoring state.
- **Data-Driven Pipeline & CSV Importer (`ItemDataImporter.cs`):** Stores shapes (`bool[]` mapped to `bool[,]`), orders, day budgets, and exponential upgrade curves in `ScriptableObject` assets. A custom RFC-4180-style CSV parser batch-generates `ItemData` assets via `SerializedObject`.

## My Role & Team Contributions

### Tú — Team Leader & Core Systems (Me)
- Architected the central `EventBus` / `GameEvent` system and integrated the 7-day campaign loop (`DayManager.cs`, `PackingResultCoordinator.cs`), including resolving cross-module Git merges.
- Refined `GridManager` collision, dynamic grid expansion (`4×4`–`8×8`), layout centering, and pivot-preserving rotation integration (`ItemView.cs`).
- Built the 21-job / 7-day balance generator (`GameBalanceSetup.cs`), Editor debug HUD (`DevCheatController.cs`), UI popups/navigation (`MainMenuUI`, `PausePopupUI`, `ConfirmPopupUI`, `LoadingScreenUI`), and end-to-end integration testing.

### Team
- **Lâm (Gameplay Interaction, Job Board & Economy):** Drag-and-drop & tooltips (`ItemView`, `ItemInfoBoxUI`), `JobBoardUI`/`JobCardUI`, `JobEconomyManager`, `TimeGaugeUI`, `TopBarHUD`, `ConfirmButtonUI`, `TutorialUI`.
- **Phát (Base Grid, Data Pipeline, Upgrades & Results):** Initial grid coordinate/placement foundation, `ItemQueueSpawner`, Upgrade system (`UpgradeData`, `UpgradeManager`, `UpgradeShopUI`, `UpgradeCardUI`), `SaveLoadManager`, `PlayerData`, `ItemDataImporter`, `OrderResultUI`, `DaySummaryUI`, `AudioManager`.

## Controls

| Action | Input |
|---|---|
| Pick up / Move / Place item | Left Mouse Drag |
| Inspect item details | Mouse Hover |
| Rotate held item 90° | `R` (while dragging) |
| Pause / Resume or close tutorial | `Esc` |
| Navigate tutorial pages | `Left` / `Right Arrow` |
| Debug HUD / `+$1000` / End Day / Max Upgrades *(Editor only)* | `F1` – `F4` |

## Project Structure

```text
Assets/_Project/
├── _Scenes/            # MainMenu.unity, PackingScene.unity, TestScenes/
├── Animations/         # Truck idle AnimatorController & clip
├── Art/ & Audio/       # UI panels, item sprites, PatrickHand font, BGM/SFX
├── Data/               # Items.csv source table
├── Prefabs/            # JobBoard, ItemView, MainMenu, Upgrade, DaySummary
├── Resources/          # ConfirmPopup.prefab
├── ScriptableObjects/  # ItemData, JobData (Day1–Day7), DayData, UpgradeData
└── Scripts/
    ├── Core/           # DayManager, EventBus, GameEvent
    ├── Data/           # ScriptableObjects & PlayerData models
    ├── Editor/         # ItemDataImporter, GameBalanceSetup, SaveLoadChecks
    ├── Managers/       # Grid, JobEconomy, Upgrade, SaveLoad, Audio
    ├── Tester/         # Runtime test runners & DevCheatController
    └── Ui/             # Packing drag-and-drop, HUD, JobBoard, Shop, Popups
```

## Run Locally

1. Install **Unity 6000.3.23f1** (with 2D URP).
2. Clone the repo:
   ```bash
   git clone https://github.com/Atus229/TruckPacking-WebGL-Portfolio.git
   ```
3. Open the folder in Unity Hub.
4. Open `Assets/_Project/_Scenes/MainMenu.unity` and press **Play** (or `PackingScene.unity` to jump straight into gameplay).

## Known Limitations & Next Steps

- **Desktop Save/Load:** `SaveLoadManager.cs` currently persists via `PlayerPrefs` on WebGL, while the non-WebGL `#else` disk-write branches are stubbed out; restoring atomic temp-file writes for Windows builds is the top priority.
- **Unwired Upgrade & Fragile Rules:** `HandlingEfficiency`, `LateGraceBuffer`, and `ItemData.IsFragile` are defined in data but not yet enforced by `JobEconomyManager` and `GridManager`.
- **Duplicate `JobSubmittedEvent` Listener:** Both `PackingResultCoordinator` and `OrderResultUI` subscribe to `JobSubmittedEvent`, triggering result population and coin SFX twice per delivery.
- **Test Framework Migration:** Move custom `MonoBehaviour` test runners (`UpgradeManagerTestRunner`, `JobEconomyTestRunner`) and Editor checks into Unity Test Framework (`EditMode` / `PlayMode`) NUnit tests.

## Credits

- **Fonts:** `PatrickHand-Regular.ttf`, `LiberationSans.ttf` (SIL OFL).
- **Art & Audio:** Custom/AI-assisted UI and item sprites; *Original/free assets used for educational portfolio purposes*.
- **Unity Packages:** URP 2D, Input System, uGUI/TextMeshPro, 2D Suite, Unity Test Framework.

## Contact

- **GitHub:** [github.com/Atus229](https://github.com/Atus229)
- **Email:** tuanhvole989@gmail.com
