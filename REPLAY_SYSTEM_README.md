# Player Replay System - Setup Instructions

This system records the player's movement and plays it back in reverse when they reach the end of a level.

## Components Created

1. **PlayerReplayRecorder.cs** - Records player state for the entire playthrough
2. **PlayerReplayPlayer.cs** - Plays back the entire recording in reverse over 5-10 seconds
3. **ReplayScreenDistortion.cs** - (Optional) Adds visual effects during playback
4. **ReplayDistortion.shader** - (Optional) Shader for screen distortion effects

## Setup Instructions

### Required Setup (Core Replay Functionality)

1. **Add Components to Player GameObject:**
   - Open your Player prefab/GameObject in the Unity Inspector
   - Add the `PlayerReplayRecorder` component
   - Add the `PlayerReplayPlayer` component

2. **Configure PlayerReplayRecorder:**
   - **Capture Interval:** 0.1 seconds (10 captures/second) balances smoothness and memory
   - Lower = smoother playback but more memory (0.05 = 20/sec)
   - Higher = less smooth but less memory (0.2 = 5/sec)
   - **Clear On Reset:** Keep checked to start fresh each loop

3. **Configure PlayerReplayPlayer:**
   - **Playback Duration:** Set to 5-10 seconds for how long the reverse playback takes (default: 8 seconds)
   - This means the entire playthrough will be condensed into this time period
   - **Main Camera:** (Optional) Reference for future distortion effects
   - **Cinemachine Dolly:** Drag your CinemachineSplineDolly component here (enables smooth camera follow during playback)
   - **Playback Damping:** Adjust for camera smoothness during replay (default: 0.5, 0.5, 0.5)
     - Lower values = faster camera response
     - Higher values = smoother but slower camera follow

4. **That's it!** The system will now:
   - Record your **entire playthrough** from start to finish
   - Play it back in reverse compressed into 5-10 seconds when you reach the end
   - Disable keyboard input during playback
   - **Automatically configure camera damping** for smooth camera follow during playback
   - Restore original camera settings after playback
   - Re-enable input after playback completes

### Optional Setup (Screen Distortion)

1. **Add Screen Distortion Component:**
   - Select your Main Camera in the hierarchy
   - Add the `ReplayScreenDistortion` component
   
2. **Configure ReplayScreenDistortion:**
   - **Replay Player:** Drag your Player GameObject here
   - **Enable Chromatic Aberration:** Creates a color-split effect
   - **Chromatic Aberration Strength:** 0.3 is good default
   - **Enable Vignette:** Darkens screen edges
   - **Vignette Strength:** 0.5 is good default
   - **Enable Color Tint:** Adds a color overlay
   - **Tint Color:** Default is a slight blue tint

3. **Ensure Shader is Accessible:**
   - The shader file should be at: `Assets/Shaders/ReplayDistortion.shader`
   - Unity will automatically compile it

## How It Works

### Recording Phase
- Records **the entire playthrough** from start to finish
- Captures player position, velocity, and facing direction
- Records at intervals (default: 10 times per second for balance)
- Stops recording when player reaches the end
- No time limit - records as long as the player takes

### Playback Phase
- Triggered by `Globals.OnReset` event
- Plays the **entire recorded playthrough** in reverse
- Compresses playback into 5-10 seconds (configurable, default: 7 seconds)
- Example: 2 minute playthrough → 7 second reverse playback
- Disables player input during playback
- Automatically calculates frame delays to fit target duration
- Completes in exactly the configured playback duration

### Integration with Existing Reset System
- The replay system hooks into your existing `Globals.OnReset` event
- Updated `OnEndEnter.cs` to account for 4 reset tasks instead of 3
- Simplified `Movement.cs` - replay system handles position reset and input
- **Works seamlessly with Cinemachine**: Temporarily adjusts damping during playback for smooth camera follow
- **Restores camera settings**: After playback, original damping values are restored

## Customization

### Adjust Playback Duration
In `PlayerReplayPlayer`:
```csharp
public float playbackDuration = 7f; // Change to 5f for faster, 10f for slower
```

### Adjust Recording Smoothness
In `PlayerReplayRecorder`:
```csharp
public float captureInterval = 0.1f; // Lower = smoother (0.05f = 20 captures/sec)
```
Note: Smoother recording uses more memory for long playthroughs

### Clear Recording Each Loop
In `PlayerReplayRecorder`:
```csharp
public bool clearOnReset = true; // Keep true for fresh recording each loop
```

### Adjust Camera Follow Smoothness During Playback
In `PlayerReplayPlayer`:
```csharp
public Vector3 playbackDamping = new Vector3(0.5f, 0.5f, 0.5f); // Lower = faster, Higher = smoother
```

### Disable Distortion Effects
Simply don't add the `ReplayScreenDistortion` component to the camera, or disable the component in the Inspector.

## Troubleshooting

**Problem:** Playback is too fast/slow
- **Solution:** Adjust `playbackDuration` in PlayerReplayPlayer (5-10 seconds recommended)

**Problem:** Playback is choppy
- **Solution:** Decrease `captureInterval` in PlayerReplayRecorder (e.g., 0.05 for smoother)

**Problem:** Using too much memory for long playthroughs
- **Solution:** Increase `captureInterval` (e.g., 0.2 for less frequent captures)

**Problem:** Screen distortion not working
- **Solution:** Make sure the shader is in the `Assets/Shaders/` folder and that the `ReplayScreenDistortion` component has the Player reference set

**Problem:** Player can still move during playback
- **Solution:** Make sure `PlayerInput` component is on the same GameObject as the replay scripts

**Problem:** Camera doesn't follow player during playback / Camera is jittery
- **Solution:** In PlayerReplayPlayer Inspector, drag your `CinemachineSplineDolly` component to the "Cinemachine Dolly" field
- **Solution 2:** Adjust the "Playback Damping" values (try 0.3-0.7 for different smoothness)

**Problem:** Camera stays disabled after playback
- **Solution:** The system automatically restores original damping settings. If this happens, check that KillBox.ResetCamera() completes properly

## Performance Notes

- Recording uses minimal CPU (just copying state data)
- Memory usage depends on playthrough length: ~10 captures/second × playthrough duration
- Example: 2 minute playthrough = 1,200 states × ~32 bytes = ~38KB (negligible)
- Even 10 minute playthrough = ~190KB (still very small)
- Screen distortion has minimal performance impact (one shader pass)
