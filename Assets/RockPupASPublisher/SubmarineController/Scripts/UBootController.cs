
using UnityEngine;
using UnityEngine.InputSystem;

namespace RockPupASPublisher.SubmarineController
{
    // This script is the controls of the Submarine
    // you can set many values,
    // but to make a fast boot or a very slow one, for example to test things out,
    // you can simply adjust thesealevelMultiplier parameter.
    // you can do this during playmode in the inspector and see how the boot runs when it is fast or slow.
    //the sealevelmultiplier is actually meant to make the boat go slower on the sea surface,
    //but you can also use it like this.
    //furthermore you can change the rigidbody mass and drag values to create different physical effects in combination with the other
    //variables ForwardSpeed,LateralSpeed,AngularSpeed which also creates effects with the drag of the rigidbody,the mass and much more.
    //Just play around 

    public class UBootController : MonoBehaviour
    {
        [Header("Input System")]
        private Submarine submarineControls;
        
        [Header("Input Values")]
        private float forwardInput;
        private float sidewaysInput;
        private float lateralMovementInput; // RZ axis for lateral movement
        private bool diveUpPressed;
        private bool diveDownPressed;
        private bool turboPressed;
        private bool lateralMovementPressed;

        [Header("Submarine Settings")]
        public GameObject waterSurface;  // the gameobject ( e.g sealevel plane or ocean plane ,where the boat not allowed to gain more height. )
        public float maxHeightAboveWater = 0.3f; // max height above water value , e.g the sealevel plane + this value , so each submarine is different in his height , you can adjust here

        public float sealevelMultiplier = 1f; // if you are on sealevel Movement can be slower if you want , adjust how slow 
                                             // in SubmarineSurfaceInteraction script this will be Set to 0,3 if you are on sealevel, if you are diving then it is 1.0
                                             

        public float ForwardSpeed = 3.5f;  // ....
        public float BackwardSpeed = 3f;
        public float UpandDownSpeed = 1f;
        public float TurboSpeed;                       // speed with turbo mode on, (if you press shift key)  gain more energy per second.
        private float movespeed;                        //value with is used to calculate between normal and turbo speed

        public float lateralSpeed = 1.8f;      //sideways speed
        public float AngularSpeed = 0.4f;         // additional rotation angular speed

        [Header("Joystick Settings")]
        public float lateralMovementDeadzone = 0.1f; // Minimum input threshold for RZ axis
        public float lateralMovementSensitivity = 1.0f; // Input sensitivity multiplier

        [Header("Components")]
        public Transform MainpropellerTransform;  // transform main propeller
        public Rigidbody rb;  // rigidbody
        public float PropellerSpeed = 500f; // the rotation speed of propeller

        [Header("Audio")]
        //SOUND
        public AudioClip normalEngineSound;
        public AudioClip turboEngineSound;
        public AudioSource submarineAudioSource; //audiosource for the motor sound 
        public bool Correctalignment; // the correct alignment ensure that rotation of x and z axis is not wrong. look at line 188

        void Awake()
        {
            // Initialize the new input system
            submarineControls = new Submarine();
        }

        void Start()
        {
            rb = GetComponent<Rigidbody>(); // get the rigidbody
        }

        void OnEnable()
        {
            submarineControls.Enable();
            
            // Subscribe to input events
            submarineControls.SubmarineActions.ForwardBackward.performed += OnForwardBackward;
            submarineControls.SubmarineActions.ForwardBackward.canceled += OnForwardBackward;
            
            submarineControls.SubmarineActions.TurnLeftRight.performed += OnTurnLeftRight;
            submarineControls.SubmarineActions.TurnLeftRight.canceled += OnTurnLeftRight;
            
            // Fixed: Use started/canceled for continuous button presses
            submarineControls.SubmarineActions.DiveUp.started += OnDiveUpStarted;
            submarineControls.SubmarineActions.DiveUp.canceled += OnDiveUpCanceled;
            
            submarineControls.SubmarineActions.DiveDown.started += OnDiveDownStarted;
            submarineControls.SubmarineActions.DiveDown.canceled += OnDiveDownCanceled;
            
            submarineControls.SubmarineActions.Turbo.performed += OnTurbo;
            submarineControls.SubmarineActions.Turbo.canceled += OnTurbo;
            
            // Lateral movement with RZ axis support
            submarineControls.SubmarineActions.LateralMovement.performed += OnLateralMovement;
            submarineControls.SubmarineActions.LateralMovement.canceled += OnLateralMovement;
        }

        void OnDisable()
        {
            // Unsubscribe from input events
            submarineControls.SubmarineActions.ForwardBackward.performed -= OnForwardBackward;
            submarineControls.SubmarineActions.ForwardBackward.canceled -= OnForwardBackward;
            
            submarineControls.SubmarineActions.TurnLeftRight.performed -= OnTurnLeftRight;
            submarineControls.SubmarineActions.TurnLeftRight.canceled -= OnTurnLeftRight;
            
            // Fixed: Unsubscribe from started/canceled events
            submarineControls.SubmarineActions.DiveUp.started -= OnDiveUpStarted;
            submarineControls.SubmarineActions.DiveUp.canceled -= OnDiveUpCanceled;
            
            submarineControls.SubmarineActions.DiveDown.started -= OnDiveDownStarted;
            submarineControls.SubmarineActions.DiveDown.canceled -= OnDiveDownCanceled;
            
            submarineControls.SubmarineActions.Turbo.performed -= OnTurbo;
            submarineControls.SubmarineActions.Turbo.canceled -= OnTurbo;
            
            submarineControls.SubmarineActions.LateralMovement.performed -= OnLateralMovement;
            submarineControls.SubmarineActions.LateralMovement.canceled -= OnLateralMovement;
            
            submarineControls.Disable();
        }

        // Input event handlers
        private void OnForwardBackward(InputAction.CallbackContext context)
        {
            forwardInput = context.ReadValue<float>();
        }

        private void OnTurnLeftRight(InputAction.CallbackContext context)
        {
            sidewaysInput = context.ReadValue<float>();
        }

        // Fixed: Handle dive up as continuous button press
        private void OnDiveUpStarted(InputAction.CallbackContext context)
        {
            diveUpPressed = true;
            Debug.Log("Dive Up STARTED - diveUpPressed: " + diveUpPressed);
        }

        private void OnDiveUpCanceled(InputAction.CallbackContext context)
        {
            diveUpPressed = false;
            Debug.Log("Dive Up CANCELED - diveUpPressed: " + diveUpPressed);
        }

        // Fixed: Handle dive down as continuous button press
        private void OnDiveDownStarted(InputAction.CallbackContext context)
        {
            diveDownPressed = true;
            Debug.Log("Dive Down STARTED - diveDownPressed: " + diveDownPressed);
        }

        private void OnDiveDownCanceled(InputAction.CallbackContext context)
        {
            diveDownPressed = false;
            Debug.Log("Dive Down CANCELED - diveDownPressed: " + diveDownPressed);
        }

        private void OnTurbo(InputAction.CallbackContext context)
        {
            turboPressed = context.performed;
        }

        // Handle lateral movement as a continuous value (perfect for RZ axis)
        private void OnLateralMovement(InputAction.CallbackContext context)
        {
            float rawInput = context.ReadValue<float>();
            
            // Apply deadzone
            if (Mathf.Abs(rawInput) < lateralMovementDeadzone)
            {
                rawInput = 0f;
            }
            
            // Apply sensitivity
            lateralMovementInput = rawInput * lateralMovementSensitivity;
            lateralMovementPressed = Mathf.Abs(lateralMovementInput) > 0.01f;
        }

        private void FixedUpdate()
        {
            // Add keyboard fallback for testing
            if (Input.GetKey(KeyCode.Space))
            {
                diveUpPressed = true;
                Debug.Log("Keyboard fallback: Space pressed - diveUpPressed: " + diveUpPressed);
            }
            if (Input.GetKey(KeyCode.LeftControl))
            {
                diveDownPressed = true;
                Debug.Log("Keyboard fallback: Ctrl pressed - diveDownPressed: " + diveDownPressed);
            }

            float waterSurfaceHeight = waterSurface.transform.position.y; // get actual sea level height

            // Check oceanplane height and limit the boat to it. (+ maxHeightAboveWater = what does it mean how high the boat can go over the water ) 
            if (transform.position.y > waterSurfaceHeight + maxHeightAboveWater)
            {
                transform.position = new Vector3(transform.position.x, waterSurfaceHeight + maxHeightAboveWater, transform.position.z);

                if (rb.velocity.y > 0)
                {
                    rb.velocity = new Vector3(rb.velocity.x, 0, rb.velocity.z); // cancel the upward speed
                }
            }

            // Forward and backwards 
            if (forwardInput > 0) // forward drive
            {
                UbootStatsManager.Instance.BootisMoving = true;

                Vector3 forwardForce = transform.forward * movespeed * sealevelMultiplier * forwardInput;
                rb.AddForce(forwardForce);

                RotateMainPropeller(MainpropellerTransform, PropellerSpeed);
            }
            else if (forwardInput < 0) // backward movement
            {
                UbootStatsManager.Instance.BootisMoving = true;

                Vector3 backwardForce = transform.forward * sealevelMultiplier * BackwardSpeed * Mathf.Abs(forwardInput);
                rb.AddForce(-backwardForce);

                RotateMainPropeller(MainpropellerTransform, -PropellerSpeed);
            }

            //dive up
            if (diveUpPressed && transform.position.y < waterSurfaceHeight)
            {
                Vector3 upwardForce = transform.up * sealevelMultiplier * UpandDownSpeed;
                rb.AddForce(upwardForce);
                Debug.Log("Applying UPWARD force: " + upwardForce + " | Position Y: " + transform.position.y + " | Water Height: " + waterSurfaceHeight);
            }
            else if (diveUpPressed)
            {
                Debug.Log("Dive Up pressed but above water - Position Y: " + transform.position.y + " | Water Height: " + waterSurfaceHeight);
            }

            // dive down
            if (diveDownPressed)
            {
                Vector3 downwardForce = -transform.up * sealevelMultiplier * UpandDownSpeed;
                rb.AddForce(downwardForce);
                Debug.Log("Applying DOWNWARD force: " + downwardForce + " | Position Y: " + transform.position.y);
            }

            // Lateral movement using RZ axis input (joystick twist)
            if (lateralMovementPressed)
            {
                // Use the dedicated lateral movement input (RZ axis)
                Vector3 sidewaysMovement = transform.right * sealevelMultiplier * lateralMovementInput * lateralSpeed;
                rb.AddForce(sidewaysMovement);
            }
            else // Steer only when not doing lateral movement
            {
                Vector3 rotationTorque = Vector3.up * sealevelMultiplier * sidewaysInput * AngularSpeed;
                rb.AddTorque(rotationTorque);
            }

            //" TURBO Mode "  if you press left shift key
            if (turboPressed)
            {
                movespeed = TurboSpeed;

                UbootStatsManager.Instance.isTurboActive = true;  // set isTurboActive in UbootStatsManager true for higher EnergyConsumption.
                UbootStatsManager.Instance.BootisMoving = true;

                if (!submarineAudioSource.isPlaying || submarineAudioSource.clip != turboEngineSound)
                {
                    submarineAudioSource.clip = turboEngineSound;
                    submarineAudioSource.Play();
                }
            }
            else  // if not presing shift normal speed
            {
                movespeed = ForwardSpeed;

                UbootStatsManager.Instance.isTurboActive = false;
                
                UbootStatsManager.Instance.BootisMoving = false;

                if (!submarineAudioSource.isPlaying || submarineAudioSource.clip != normalEngineSound)
                {
                    submarineAudioSource.clip = normalEngineSound;
                    submarineAudioSource.Play();
                }
            }

            // Correct alignment ensures that the boat does not move in the wrong direction after a collision
            if (Correctalignment == true)
            {
                Vector3 currentRotation = transform.eulerAngles;
                transform.eulerAngles = new Vector3(0, currentRotation.y, 0);
            }

            // pitch the sound of the submarine motor depending on the speed of rigidbody
            if (submarineAudioSource != null)
            {
                submarineAudioSource.pitch = rb.velocity.magnitude / 3.5f;
            }
        }

        // PROPELLER You can rotate the main rotor here, you have 3 possible axes, your propeller model axis is the basis for choosing between these 3
        void RotateMainPropeller(Transform propeller, float rotationSpeed)
        {
            // roate propeller in x axis
            // propeller.Rotate(Vector3.right, rotationSpeed * Time.deltaTime);

            // roate propeller in y axis (standart mode)
            propeller.Rotate(Vector3.up, rotationSpeed * Time.deltaTime * sealevelMultiplier);

            // roate propeller in z axis
            // propeller.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
        }
    }
}











