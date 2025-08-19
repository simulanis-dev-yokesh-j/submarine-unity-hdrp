using UnityEngine;

namespace RockPupASPublisher.SubmarineController
{
    // this script reset the rotation 

    public class RotationReset : MonoBehaviour
{
    public float maxRotationX = 3f;  // max allowed rotation x
    public float maxRotationZ = 3f; // max allowed rotation z

    private Quaternion originalRotation; // store start rotation
    private float resetTime = 2f;  // time to return to rotate to start values
    private float resetTimer = 0f;  // timer itself for rotation

    void Start()
    {
            originalRotation = transform.rotation;
    }

    void Update()
    {
        CheckRotation();
    }

    void CheckRotation()
    {
        // check the rotation in x and z
        float rotationX = Mathf.Abs(transform.rotation.eulerAngles.x);
        float rotationZ = Mathf.Abs(transform.rotation.eulerAngles.z);

        // check if rotation get off max allowed values
        if (rotationX > maxRotationX || rotationZ > maxRotationZ)
        {
            // start the reset timer
            resetTimer += Time.deltaTime;

            // if timer is ready set back rotation
            if (resetTimer >= resetTime)
            {
                ResetRotation();
                resetTimer = 0f; // set back timer
            }
        }
        else
        {
            // reset timer 
            resetTimer = 0f;
        }
    }

    void ResetRotation()
    {
        // reset the rotation of submarine to start value
        transform.rotation = Quaternion.Slerp(transform.rotation, originalRotation, Time.deltaTime * resetTime);
    }
    }
}
