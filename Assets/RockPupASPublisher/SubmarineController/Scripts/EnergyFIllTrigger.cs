using System.Collections;
using System.Collections.Generic;
using UnityEngine;



namespace RockPupASPublisher.SubmarineController
{
    public class EnergyFIllTrigger : MonoBehaviour
{


    public float EnergyFillAmount = 1f;






    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Submarine"))
        {



            float currentEnergy = UbootStatsManager.Instance.Energy;  // Get actual Energy Level From Manager script

             // call add energy function   

            EnergyADDFunction(currentEnergy);


        }
    }



    void EnergyADDFunction(float currentEnergy)    // this function calculates the padding value and then executes it in the "UbootStatsmanager script".
                                                   
        {

       
        // here is space for sounds, speech, effects


        // every 2 seconds add 10 energy 
       


        if (Time.time % 2f < 0.1f)  // checks whether the current time is within an interval of 2 seconds
        {

            // add a maximum of 10 oxygen, limited to a maximum value of 100
            float amountToAdd = Mathf.Min(EnergyFillAmount, 100f - currentEnergy); 
            amountToAdd = Mathf.Round(amountToAdd * 10f) / 10f;  // rounds to one decimal 

            // adds the energy, the function is in the " UbootStatsManager script "
            UbootStatsManager.Instance.EnergyFill(amountToAdd);

        }
    }


    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Submarine"))
        {

            // here you can add logic if trigger exit




        }
    }

}}

