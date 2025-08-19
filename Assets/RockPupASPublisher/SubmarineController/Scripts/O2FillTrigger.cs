using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RockPupASPublisher.SubmarineController
{
    // this script is to fill up oxygen(O2)

    public class O2FillTrigger : MonoBehaviour
{
   
   
    public float FillOxygenAmount = 1f;
   





    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Submarine"))
        {
            


                float currentOxygen = UbootStatsManager.Instance.Oxygen; //get actual O2 Level From Managr script
                Dofilloxygen(currentOxygen);  // call add oxygen function 



            
        }
    }



    void Dofilloxygen(float currentOxygen)   // this function calculates the padding value and then executes it in the UbootStatsmanager.
                                                 
        {

        
        // Here is space for sounds, speech, effects


        // the following adds all 2 seconds 10 oxygen added
       
        if (Time.time % 2f < 0.1f)  //checks whether the current time is within an interval of 2 seconds
        {

            // add a maximum of 10 oxygen, limited to a maximum value of 100
            float amountToAdd = Mathf.Min(FillOxygenAmount, 100f - currentOxygen); // add a max of 100 oxygen
            amountToAdd = Mathf.Round(amountToAdd * 10f) / 10f; // rounds to one decimal place

            // adds the oxygen, the function is in the UbootStatsManager script
           
            UbootStatsManager.Instance.filloxygen(amountToAdd);


        }
    }


    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Submarine"))
        {

            // here you can add logic if you exits the O2 fill trigger




        }
    }

}
}

