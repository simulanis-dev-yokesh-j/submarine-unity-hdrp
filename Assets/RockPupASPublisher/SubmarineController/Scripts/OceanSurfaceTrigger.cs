using UnityEngine;

namespace RockPupASPublisher.SubmarineController
{
    // // this script checks whether you reach the water surface

    public class OceanSurfaceTrigger : MonoBehaviour
{
    public AudioSource audioSource; // audiosource for playing teh sounds
    public AudioClip surfacingSound; // dive up sound
    public AudioClip divingSound; // dive down sound

    private void OnTriggerEnter(Collider other)
    {
        // check if  trigger object is the submarine
        if (other.CompareTag("Submarine"))
        {
            // sound plays if the submaine reach water level
            audioSource.clip = surfacingSound;
            audioSource.Play();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // check if the submarine leaves the trigger
        if (other.CompareTag("Submarine"))
        {
            // play sound if the sumarine leaves the water surface
            audioSource.clip = divingSound;
            audioSource.Play();
        }
    }
}
}