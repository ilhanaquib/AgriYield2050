# AgriYield 2050 - Future Paddy Farming (Unity VR)

A playable VR version of the "Future Paddy Farming" storyboard. It has eight steps and runs in order:

| # | Storyboard panel | What the player does |
|---|------------------|----------------------|
| 1 | Agritech Hub Briefing | Reads the hologram briefing, presses **START MISSION** |
| 2 | Field Inspection & Planning | Presses **SCAN FIELD** -> "Soil Health: Good. Water Level: Low." |
| 3 | Precision Planting | Presses **DEPLOY DRONE** -> the drone plants all six paddies |
| 4 | Real-Time Water Management | **Holds** the valve button to flood the field, releases at the optimal level |
| 5 | Integrated IoT Feedback Loop | Presses **IRRIGATION ON** -> HTTP call to an ESP32 (or simulated) |
| 6 | Crisis Event: Pest Outbreak | Sky darkens, alert flashes; **DEPLOY PEST CONTROL** (faster = less yield loss) |
| 7 | Harvest Operations | Crop ripens, **START HARVEST** drives the combine through every paddy |
| 8 | Yield & Resource Feedback | Summary panel: yield %, water used / wasted, pest response, soil health |

## Open it

1. Unity Hub -> **Add project from disk** -> select this folder. Use any **Unity 6 (6000.x)** editor. If Hub warns about the version, pick the Unity 6 you have installed. Package Manager may also offer to update packages; accepting is fine.
2. On first open the scene `Assets/Scenes/AgriYield2050.unity` is **built automatically** (menu **AgriYield > Build Scene** rebuilds it).
3. **Edit > Project Settings > XR Plug-in Management** -> tick **OpenXR** on the PC tab (and the Android tab for Quest builds). Under OpenXR add the **Oculus Touch Controller Profile** (or the profile for your headset).
4. Open the scene and press **Play**.

## Controls

- **VR:** point a controller at a button and pull trigger (or grip). Trigger is held for the valve.
- **No headset (Editor test mode):** WASD move, mouse look, left click = press, **N** = skip to the next step.

## Real hardware (step 5)

By default the hardware call is simulated. To drive a real device:

1. Flash `Hardware/ESP32_Irrigation/ESP32_Irrigation.ino` onto an ESP32 (set Wi-Fi name and password); the serial monitor prints its IP.
2. In the scene select **IoTBridge**, tick **Enable Hardware** and set **Host** to that IP.
3. The headset/PC must be on the same network. HTTP is allowed by the project's Player Settings.

## Quest standalone build

File > Build Profiles > Android, switch platform, then Build and Run. **AgriYield > Apply Quest-friendly Player Settings** sets ARM64, IL2CPP and Android API 29+.

## Code map (`Assets/Scripts`)

- `GameManager`, `StepBase`, `*Step.cs`: the eight storyboard steps
- `Paddy`, `FieldState`: water, rice growth, harvest, metrics
- `SeedDrone`, `PestSwarm`, `Harvester`, `IoTBridge`: actors and hardware link
- `XRRigSetup`, `ControllerPose`, `PointerRaycaster`, `DesktopController`, `InputShim`: input, with no XR Interaction Toolkit dependency
- `HoloButton`, `WorldLabel`, `Interactable`, `Mats`: UI and interaction helpers
- `Editor/AgriYieldSceneBuilder.cs`: builds the scene (all visuals are Unity primitives, ready to swap for real models)

## Tuning ideas

- Water: `WaterStep.flowRate`, `Paddy.targetWater`
- Pest damage curve: `PestStep.Resolve` (max 30% loss at 40 s)
- Yield formula: `SummaryStep.OnBegin`
- Replace primitive models (drone, combine, paddies) with imported assets; the scripts only need the same component references.
