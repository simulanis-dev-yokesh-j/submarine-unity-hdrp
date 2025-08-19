using System.Collections;
using UnityEngine;

namespace RockPupASPublisher.SubmarineController
{

    public class FreeLookCamera : MonoBehaviour
{
    public float rotationSpeed = 2f;
    public float returnSpeed = 1f; // the return speed of camera 
    public float returnDuration = 3f;  // duration of return action

    public bool allowHorizontalRotation = true; 

    private Transform myTransform;  // the transform of the cam
    private bool isFreeLooking = false;

    private Quaternion initialRotation;

    void Start()
    {
        myTransform = transform;
        initialRotation = myTransform.localRotation;  // stores the initial rotation 
    }

    void Update()
    {
         // check if Mouse Button two is pressed
        if (Input.GetMouseButtonDown(2))
        {
            isFreeLooking = true;
        }

             // check if Mouse Button two is released
            if (Input.GetMouseButtonUp(2))
        {
            isFreeLooking = false;
            ResetRotation();
        }

            // if the right mouse button is pressed and horizontal rotation is allowed, enable free viewing
            if (isFreeLooking && allowHorizontalRotation)
        {
            float mouseX = Input.GetAxis("Mouse X") * rotationSpeed;
            float mouseY = -Input.GetAxis("Mouse Y") * rotationSpeed; // reversal of the Y-axis for more natural control

                // rotate the camera according to the mouse movement (local rotation)
                myTransform.Rotate(Vector3.up * mouseX, Space.Self);
                myTransform.Rotate(Vector3.right * mouseY, Space.Self);
        }
    }

    void ResetRotation()
    {
            // start the coroutine for return to the initial rotation
            StartCoroutine(LerpRotation(initialRotation, returnDuration));
    }

    IEnumerator LerpRotation(Quaternion targetRotation, float duration)
    {
        float elapsedTime = 0f;
        Quaternion startRotation = myTransform.localRotation;

        while (elapsedTime < duration)
        {
            myTransform.localRotation = Quaternion.Lerp(startRotation, targetRotation, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

            // ensure that the rotation lands exactly on the target
            myTransform.localRotation = targetRotation;
    }
}
}