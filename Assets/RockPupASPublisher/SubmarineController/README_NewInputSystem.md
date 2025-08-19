# Unity New Input System Implementation for UBoot Controller

## Overview
This package provides a complete migration from Unity's legacy input system to the new Input System for the submarine controller.

## Files Included
- `Submarine_Controls.inputactions` - Input Actions asset with WASD configuration
- `SubmarineInputHandler.cs` - Input handler using new Input System
- `UBootController_NewInput.cs` - Updated submarine controller

## Setup Instructions

### 1. Install New Input System Package
1. Open Unity Package Manager (Window → Package Manager)
2. Switch to "Unity Registry"
3. Search for "Input System"
4. Install "Input System" package
5. When prompted, click "Yes" to enable new backend

### 2. Enable New Input System
1. Go to Edit → Project Settings → Player
2. Under "Active Input Handling", select "Input System Package (New)"
3. Restart Unity when prompted

### 3. Configure Input Actions
1. Select `Assets/Input/Submarine_Controls.inputactions`
2. In Inspector, click "Generate C# Class" (optional)
3. Set class name to "SubmarineControls" if generating

### 4. Replace Controller
**Option A: Use New Controller**
1. Replace your existing UBootController with UBootController_NewInput
2. Assign the Input Action Asset in the inspector

**Option B: Update Existing Controller**
1. Add `SubmarineInputHandler` component to your submarine GameObject
2. Assign the `Submarine_Controls.inputactions` asset to the Input Action Asset field
3. Update your UBootController script to use the new input handler

## WASD Configuration

### Move Action (Vector2)
- **W**: Forward (Vector2.up)
- **S**: Backward (Vector2.down)
- **A**: Left (Vector2.left)
- **D**: Right (Vector2.right)
- **Combinations**: Diagonal movement supported

### Additional Controls
- **Space**: Dive up
- **Left Ctrl**: Dive down
- **Left Shift**: Turbo mode
- **Middle Mouse Button**: Strafe mode (hold + A/D for lateral movement)

## Code Usage

```csharp
// In your controller script:
public SubmarineInputHandler inputHandler;

void Update()
{
    float forward = inputHandler.GetForwardInput();
    float lateral = inputHandler.GetLateralInput();
    bool turbo = inputHandler.turboPressed;
    bool strafing = inputHandler.IsStrafing();
}
```

## Troubleshooting

### Error: "Input Action Asset not found"
- Ensure `Submarine_Controls.inputactions` is in Assets/Input/
- Assign the asset manually in the inspector

### Error: "SubmarineControls action map not found"
- Check the Input Actions asset has an action map named "SubmarineControls"

### Input not responding
- Verify New Input System is enabled in Project Settings
- Check that the Input Action Asset is assigned
- Ensure the submarine has both Rigidbody and the new controller components

## Migration from Legacy Input
The new system replaces:
- `Input.GetAxis("Horizontal")` → `inputHandler.GetLateralInput()`
- `Input.GetAxis("Vertical")` → `inputHandler.GetForwardInput()`
- `Input.GetKey(KeyCode.Space)` → `inputHandler.diveInput > 0`
- `Input.GetKey(KeyCode.LeftShift)` → `inputHandler.turboPressed`
- `Input.GetMouseButton(2)` → `inputHandler.strafePressed`
