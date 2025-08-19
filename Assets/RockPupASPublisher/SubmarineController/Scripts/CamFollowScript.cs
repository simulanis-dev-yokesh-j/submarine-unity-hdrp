

using UnityEngine;

namespace RockPupASPublisher.SubmarineController
{

	public class CamFollowScript : MonoBehaviour
{

	// the target we are following
	public Transform target;
	// the distance in the x-z plane to the target
	public float distance = 10.0f;
	// the height we want the camera to be above the target
	public float height = 5.0f;
	 
	public float heightDamping = 2.0f;
	public float rotationDamping = 3.0f;



	void FixedUpdate()
	{
		//  if we don't have a target return
		if (!target) return;

		// calculate the current rotation angles
		float wantedRotationAngle = target.eulerAngles.y;
		float wantedHeight = target.position.y + height;

		float currentRotationAngle = transform.eulerAngles.y;
		float currentHeight = transform.position.y;

		// damp the rotation around the y-axis
		currentRotationAngle = Mathf.LerpAngle(currentRotationAngle, wantedRotationAngle, rotationDamping * Time.deltaTime);

		// damp the height
		currentHeight = Mathf.Lerp(currentHeight, wantedHeight, heightDamping * Time.deltaTime);

		// convert the angle into a rotation
		var currentRotation = Quaternion.Euler(0, currentRotationAngle, 0);

		// set the position of the camera on the x-z plane to:
		// distance meters behind the target
		transform.position = target.position;
		transform.position -= currentRotation * Vector3.forward * distance;

		// set the height of the camera
		transform.position = new Vector3(transform.position.x, currentHeight, transform.position.z);

		// always look at the target
		transform.LookAt(target);
	}
	}
}
