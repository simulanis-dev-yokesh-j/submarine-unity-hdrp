using System.Collections;
using UnityEngine;

namespace RockPupASPublisher.SubmarineController
{


    public class RotateAroundCamera : MonoBehaviour
{
    public Transform uboot; // the submarine transform
    public float rotationspeed = 2f;
    public float resetDampingFactor = 2f;  // damping for return to origin rotation
    public bool enableReset = true;  // bool to reset the rotation

    private bool isRotating = false;
    private Quaternion initialLocalRotation;
    private Vector3 initialLocalPosition;

    void Start()
    {
        initialLocalRotation = transform.localRotation;  // stores rotation
        initialLocalPosition = transform.localPosition;  // stores position
    }




    void LateUpdate()
    {
          // check mouse
        if (Input.GetMouseButtonDown(1))
        {
            isRotating = true;
        }

         // check if released mouse 
        if (Input.GetMouseButtonUp(1))
        {
            isRotating = false;
            if (enableReset)
            {
                ResetRotation();
            }
        }

         // only rotate if mouse button 2 is pressed
        if (isRotating)
        {
            // get mouse
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

                // rotate the camera horizontally and vertically around the submarine
                transform.RotateAround(uboot.position, Vector3.up, mouseX * rotationspeed);
            transform.RotateAround(uboot.position, transform.right, -mouseY * rotationspeed);
        }
    }

    void ResetRotation()
    {
            // start the coroutine for the return to the original rotation 
            StartCoroutine(LerpRotation(initialLocalRotation, initialLocalPosition, resetDampingFactor));
    }

    IEnumerator LerpRotation(Quaternion targetLocalRotation, Vector3 targetLocalPosition, float damping)
    {
        float elapsedTime = 0f;
        Quaternion startLocalRotation = transform.localRotation;
        Vector3 startLocalPosition = transform.localPosition;

        while (elapsedTime < 1f)
        {
            transform.localRotation = Quaternion.Slerp(startLocalRotation, targetLocalRotation, elapsedTime);
            transform.localPosition = Vector3.Lerp(startLocalPosition, targetLocalPosition, elapsedTime);
            elapsedTime += Time.deltaTime * damping;
            yield return null;
        }

            //ensure that the local rotation and position land exactly on the target
            transform.localRotation = targetLocalRotation;
        transform.localPosition = targetLocalPosition;
    }
    }
}

