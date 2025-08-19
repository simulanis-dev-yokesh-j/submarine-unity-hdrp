using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//this script repair the hull if you enter. you can simply call UbootStatsManager.Instance.Hull = 100; , but you can do this in your repairshop or with Ui button ,or other methods.



namespace RockPupASPublisher.SubmarineController
{
    public class HullRepair : MonoBehaviour
{

        public AudioSource repairSound;



        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Submarine"))
            {


                UbootStatsManager.Instance.Hull = 100;  // repair hull
                UbootStatsManager.Instance.DamageHullDisplay.color = Color.white;

                if (repairSound != null)  // play audio 
                {
                    repairSound.Play();
                }


            }
        }

    }
}
