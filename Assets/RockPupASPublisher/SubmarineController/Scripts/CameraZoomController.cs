using UnityEngine;

namespace RockPupASPublisher.SubmarineController
{

    public class CameraZoomController : MonoBehaviour



{
    public Transform target;  // the target object camera face
    public float zoomSpeed = 5f;
    public float minDistance = 2f;
    public float maxDistance = 20f;

    void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        float distance = Vector3.Distance(transform.position, target.position);

        // change distance based on mouse wheele
        distance = Mathf.Clamp(distance - scroll * zoomSpeed, minDistance, maxDistance);

            // calculate the new position of the camera 
        Vector3 direction = transform.position - target.position;
        Vector3 newPosition = target.position + direction.normalized * distance;

            // set the camera to the new position
            transform.position = newPosition;

        // adjust camera to target
       transform.LookAt(target.position);
    }
    }
}
