using UnityEngine;


namespace RockPupASPublisher.SubmarineController
{
    public class CHangeCamera : MonoBehaviour
{


    public GameObject MainCameraObject; // assignment of the main camera in the Inspector 
    public GameObject PilotCameraObject; // assignment of the pilot camera in the Inspector 

        void Update()
    {
        // switch camera mode
        if (Input.GetKeyDown(KeyCode.T)) // check if pressed key T
        {
            if (MainCameraObject.activeSelf)
            {
                // deactivate main cam and activate pilot cam
                MainCameraObject.SetActive(false);
                PilotCameraObject.SetActive(true);
            }
            else
            {
                // deactivate pilot cam and activate main cam
                MainCameraObject.SetActive(true);
                PilotCameraObject.SetActive(false);
            }
        }
    }
    }
}




