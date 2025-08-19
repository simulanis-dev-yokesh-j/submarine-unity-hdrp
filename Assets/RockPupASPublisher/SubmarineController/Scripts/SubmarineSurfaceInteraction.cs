using UnityEngine;


namespace RockPupASPublisher.SubmarineController
{


    public class SubmarineSurfaceInteraction : MonoBehaviour
{


    //this script deals with surfacing and submerging.At the ocean or your water you should attach a collider/or gameobject with the tag "OceanPlane". 
    //a BoxCollider is well suited for this because you can then set the range when a TriggerEnter and TriggerExit occurs and thus determine when the up/down
    //sound is played and in this case also when the boat starts simulating the swinging on the sea surface.

    // Important:   
    // only the model of the boat is swinging, not the whole boat itself, otherwise the swinging transform logig and the rigidity logic of the submarine's rigid body may not be compatible/ or work good.

    public UBootController ubootcontroller;
    public AudioSource audioSource;
    public AudioClip surfacingSound;
    public AudioClip divingSound;

    public GameObject visualModel; // child GameObject that represents the visual model 

    public float amplitudeY = 0.2f; // amplitude of the vertical oscillation 
    public float frequencyY = 0.75f; // frequency of the vertical oscillation 

    public float amplitudeRoll = 2f; // amplitude of the rolling movement
    public float frequencyRoll = 0.6f; //frequency of the rolling movement

    public float amplitudePitch = 1f; 
    public float frequencyPitch = 0.5f; 

    private bool isFloating = false;   // bool to simulate the swinging  if true boat is swinging. 
    private Vector3 originalLocalPosition;     //the original rotation 
    private Quaternion originalLocalRotation;  // the original position 

        private void Start()
    {
        // save the original local position and rotation of the visual model
        
        originalLocalPosition = visualModel.transform.localPosition;
        originalLocalRotation = visualModel.transform.localRotation;
    }

    private void Update()
    {
        if (isFloating)
        {






                // simulation of the swing movement 

                float newY = originalLocalPosition.y + amplitudeY * Mathf.Sin(Time.time * frequencyY);
            float roll = amplitudeRoll * Mathf.Sin(Time.time * frequencyRoll);
            float pitch = amplitudePitch * Mathf.Sin(Time.time * frequencyPitch);

            visualModel.transform.localPosition = new Vector3(originalLocalPosition.x, newY, originalLocalPosition.z);
            visualModel.transform.localRotation = originalLocalRotation * Quaternion.Euler(pitch, 0, roll);
        }


    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("OceanPlane"))  // if you trigger the Ocean surface object (plane, box collider ...) with tag " OceanPlane" 
        {


            ubootcontroller.sealevelMultiplier = 0.3f;
            

            isFloating = true;      // if swinging is true   
            
            audioSource.clip = surfacingSound;   // play the Sound
            audioSource.Play();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("OceanPlane")) // if you leave your ocean plane (trigger exit )
        {

            ubootcontroller.sealevelMultiplier = 1f;

            isFloating = false;  // swinging off

            // reset the local position and rotation of the visual model
            
            visualModel.transform.localPosition = originalLocalPosition;
            visualModel.transform.localRotation = originalLocalRotation;
            audioSource.clip = divingSound;
            audioSource.Play();
        }
    }
}
}