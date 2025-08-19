

using UnityEngine;
namespace RockPupASPublisher.SubmarineController
{
    public class CameraController : MonoBehaviour
{
    public GameObject targetObject;
    public float baseHeight = 5f;
    public float heightDamping = 2f;
    public float rotationDamping = 3f;
    public float heightAngleMultiplier = 0.1f;
    public float minDistance = 2f; //min allowed distance
    public float maxDistance = 20f; //max allowed distance
    public float scrollSpeed = 5f; // scroll speed

    private Transform myTransform;
    private Transform targetTransform;
    private float distance = 10f;


    /// <summary>
     
    
    

    void Start()
    {
        myTransform = transform;
        if (targetObject != null)
        {
            targetTransform = targetObject.transform;
        }

       

    }

    void LateUpdate()
    {
        if (targetObject == null || targetTransform == null)
        {
            return;
        }

        // change adjustment of distance based on Mouse wheele
        
       // float scroll = Input.GetAxis("Mouse ScrollWheel");
       // distance = Mathf.Clamp(distance - scroll * scrollSpeed, minDistance, maxDistance);


       


        
        float wantedRotationAngle = targetTransform.eulerAngles.y;
        float wantedHeight = targetTransform.position.y + baseHeight - (distance * heightAngleMultiplier);

        float currentRotationAngle = myTransform.eulerAngles.y;
        float currentHeight = myTransform.position.y;

      
        currentRotationAngle = Mathf.LerpAngle(currentRotationAngle, wantedRotationAngle, rotationDamping * Time.deltaTime);

        
        currentHeight = Mathf.Lerp(currentHeight, wantedHeight, heightDamping * Time.deltaTime);

       
        Quaternion currentRotation = Quaternion.Euler(0, currentRotationAngle, 0);

       
        myTransform.position = targetTransform.position;
        myTransform.position -= currentRotation * Vector3.forward * distance;

        
        myTransform.position = new Vector3(myTransform.position.x, currentHeight, myTransform.position.z);

        
        myTransform.LookAt(targetTransform);
    }
    }
}


