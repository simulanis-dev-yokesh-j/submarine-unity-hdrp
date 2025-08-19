# Joystick Setup Instructions for UBoot Controller

## Rz Axis + A/D Keys Configuration

This setup allows you to use a joystick's Rz (rotation Z) axis for forward/backward movement along with A/D keys for left/right steering.

## Input Configuration

### Move Action (Vector2)
- **Joystick Rz Axis (Forward/Backward)**: Maps to Y-axis
- **A/D Keys (Left/Right)**: Maps to X-axis

### Joystick Bindings Added:
- **Joystick Stick Up/Down**: Forward/backward movement
- **Joystick Rz Axis**: Alternative forward/backward control
- **A/D Keys**: Left/right steering (works alongside joystick)

## Setup Steps

### 1. Connect Your Joystick
- Plug in your joystick/gamepad
- Windows should auto-detect it as "HID-compliant game controller"

### 2. Configure Input Actions
The `Submarine_Controls.inputactions` file already includes:
- **Move**: 2D Vector composite with WASD + Joystick support
- **Dive**: 1D Axis with Space/Ctrl + Gamepad triggers
- **Turbo**: Button with Left Shift + Gamepad shoulder buttons
- **Strafe**: Button with Middle Mouse + Gamepad shoulder buttons

### 3. Joystick Axis Mapping
For most joysticks:
- **Stick Y-axis**: Forward/backward
- **Stick X-axis**: Left/right (alternative to A/D)
- **Rz Axis**: Twist control for forward/backward
- **Triggers**: Dive up/down

### 4. Testing Your Joystick
1. Open Unity Input Debugger (Window → Analysis → Input Debugger)
2. Go to "Devices" tab
3. Find your joystick and test axis movements
4. Note which axis corresponds to your joystick's twist (usually Rz)

### 5. Custom Axis Mapping
If your joystick uses different axes:

1. Select `Assets/Input/Submarine_Controls.inputactions`
2. Open in Input Actions editor
3. Under "Move" action, add new bindings:
   - `<Joystick>/stick/y` for forward/backward
   - `<Joystick>/rz` for twist control
   - `<Joystick>/stick/x` for left/right

### 6. Code Usage
```csharp
// In your controller:
float forward = inputHandler.GetForwardInput();  // Joystick Y or Rz
float lateral = inputHandler.GetLateralInput();  // A/D keys or Joystick X
```

## Common Joystick Configurations

### Logitech Extreme 3D Pro:
- **Stick Y**: Forward/backward
- **Stick X**: Left/right
- **Stick Twist (Rz)**: Alternative forward/backward
- **Trigger**: Primary fire
- **Thumb buttons**: Turbo/strafe

### Thrustmaster T.16000M:
- **Stick Y**: Forward/backward
- **Stick X**: Left/right
- **Stick Twist (Rz)**: Alternative forward/backward
- **Throttle**: Dive control

### Xbox/PlayStation Controller:
- **Left Stick**: Move (already configured)
- **Right Stick**: Alternative move
- **Triggers**: Dive
- **Bumpers**: Turbo/strafe

## Troubleshooting

### Joystick Not Detected
1. Check Windows Device Manager
2. Ensure drivers are installed
3. Try different USB ports

### Wrong Axis Response
1. Use Input Debugger to identify correct axis names
2. Update bindings in Input Actions editor
3. Common axis names: `stick`, `rz`, `z`, `x`, `y`

### Calibration Issues
1. Calibrate joystick in Windows Game Controllers panel
2. Reset to default settings
3. Test in Unity Input Debugger

## Testing
1. Enter Play Mode
2. Move joystick stick/twist
3. Press A/D keys simultaneously
4. Verify submarine responds correctly to all inputs
