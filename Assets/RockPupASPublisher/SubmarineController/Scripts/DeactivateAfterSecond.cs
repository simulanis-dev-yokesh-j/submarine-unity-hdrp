using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RockPupASPublisher.SubmarineController
{

    // deactivate after time script , invoke 


    public class DeactivateAfterSecond : MonoBehaviour
{
    // start is called before the first frame update
    public GameObject targetGameObject;
    public AudioSource audioSource;
    public AudioClip soundClip;

    public float Time;

    void OnEnable()
    {
       

        if (audioSource != null && soundClip != null)
        {
            audioSource.clip = soundClip;
            audioSource.Play();
        }

        Invoke("deactivateObjekt", Time);
    }


    

    // update is called once per frame
    void deactivateObjekt()
    {
        if (targetGameObject != null)
        {
            targetGameObject.SetActive(false);
        }
    }


    }

}