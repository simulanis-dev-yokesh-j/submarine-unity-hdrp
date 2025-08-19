using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace RockPupASPublisher.SubmarineController
{

    // this script is for displaying the UI and also issues the corresponding warnings for low, energy low and oxygen low, hull.
    // It also controls that the submarine lights up in red when it collides somewhere and a counterforce is generated.

   // at the end of the script you find the function for collision detection "OnCollisionEnter"
   // the function that inflicts the damage (or subtracts value from hull "AddDamage"  and the function " HullDestroyed  called in lin 393 "  if the ship should be destroyed or out of service or whatever etc....



    public class UbootStatsManager : MonoBehaviour
{
    public static UbootStatsManager Instance;


    //depth
    public float Depth;                         //depth value
    public TextMeshProUGUI deepDisplay;
    public float DepthWarning;                  // depth warning 
    public float DepthCritical;                 // Critical depth at which there is extreme danger
    public TextMeshProUGUI DepthWarningText;    // Text UI for depth warnings
    
    public GameObject SeaLevelForDepth;         // set the sea level here, e.g. OceanPlane 





     // O2 Oxygen
    public float Oxygen;                               // main oxygen value

    public TextMeshProUGUI OxygenDisplay;              // O2 value in UI

    public float Oxygenconsumptionpersecond = 0.1f;     // Oxygen consumption per second

    public float O2Low;                                 //O2 low value
    public float O2Critical;                            //O2 critical value
    public TextMeshProUGUI O2WarningText;               //O2 Warning text in UI 





    //HULL 
    public float Hull;                                                // current  hull value   
    public TextMeshProUGUI DamageHullDisplay;                         // hull Damage Text 

    public float HullLow;                                             // hull low value  
    public float HullCritical;                                        // hull critical
    public TextMeshProUGUI HullWarningText;                           // hull warning text in UI 



   // text will be red if damage occur
    private float huelleDamageTimer = 0f;                     
    private const float HULL_WARNING_DURATION = 1f;     // time the warning shows up
    
    //damage that will be occur
    public float minDamage = 0.01f; //damage if collision
    
    //counterforce: add force to opposite direction point after collision
    public float CounterForce = 1f; // factor to adjust the strength of the counterforce




    // the submarine
    public GameObject Uboot;                                    // the submarine
    public Rigidbody UbootRigid;                                // rigidbody of submarine
    private UbootStatsManager ubootStatsManagerInstance;        //instance if the manager is to be transferred to other levels at level load, also necessary to access it from other scripts 



    // the small submarine image above stats
    // the color of the small UI image of the ubmarine
    public Image BootSideImage;                 // the image in UI 
    private Color originalSideImageColor;        // the color of the image in UI
    private Color originalHuelleTextColor;       // the color of the text  in UI



    //Energie
    public float Energy;                                        // mainenergy value   
    public TextMeshProUGUI energyDisplay;                     // energy text 
    public float EnergyLow;                                   // energy low value  
    public float EnergyCritical;                              // energy critical  
    public TextMeshProUGUI EnergyWarningText;                 // warning textmesh 



    
    // FOR TURBOMODE // only if this is activated in the UbootController script and if  ismoving = true should more energy be billed in "TurboMode"

    public float NormalEnergiyvConsumptionPerSecond = 0.1f;        // standart energy consumption  
    public float TurboEnergyConsumptionPerSecond = 0.5f;           // increased energy consumption in "TurboMode" 
    public bool isTurboActive = false;                         // bool if "TurboMode" is activted
    public bool BootisMoving;                                  // bool if ismoving


    //AUDIO and Rigidbody
    public AudioSource audioSource;         // Audiosource 
    private Rigidbody rb;                //.....
    public AudioClip[] DamageSounds;     // Audoclips if Damage





    // the states if parameters are empty 
    private bool isEnergyEmpty = false;         // if energy is empty
    private bool isO2Empty = false;             // if oxygen is empty
    private bool isHuelleDestroyed = false;     // if hull value  = 0 




        // this section creates an instance of this script and ensures that there is only one UbootStastsmanager.
        // one advantage of making a script into an instance is that you can easily access the variables from other scripts. ( and the script can be transported in another Level.

        private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject); // ensure its only one instance otherwise destroy
        }
        else
        {
                Instance = this;
        }
    }



    void Start()
    {

        UbootRigid = Uboot.GetComponent<Rigidbody>();  // get the rigidbody 

            RefreshDisplay();   // update all values 

    }


   



    void Update()
    {


            


            // current oxygen o2 consumption calculate
            consumingoxygen(Oxygenconsumptionpersecond * Time.deltaTime);


            // also possible Calculate the energy consumption in a separate function
            EnergyConsumption();



        // calculate the depth based on the difference between the Y-position of the sea level and the submarine
      
        if (SeaLevelForDepth != null)
        {
            // Depth must be a negative number to represent depth below sea level
            
            Depth = Uboot.transform.position.y - SeaLevelForDepth.transform.position.y;
        }



       


        // Reset colors after damage
        
        if (huelleDamageTimer > 0)
        {
            huelleDamageTimer -= Time.deltaTime;
            if (huelleDamageTimer <= 0)
            {
                // reset hull text color
                HullWarningText.color = originalHuelleTextColor;
               
                 // reset sideimage image color
                BootSideImage.color = Color.white;
            }

        }


    }






    // ENEERGYCONSUMPTION

    void EnergyConsumption()
    {

        // Check if  turbo mode is active
        
        if (isTurboActive && BootisMoving)
        {
            // If Turbo is active, use the Turbo energy consumption per second 
            
            Energy -= TurboEnergyConsumptionPerSecond * Time.deltaTime;
        }
        else
        {
            // If Turbo is not active, use the normal energy consumption per second
            
            Energy -= NormalEnergiyvConsumptionPerSecond * Time.deltaTime;
        }

        // Check energy is 0 or less
        
        if (Energy <= 0)
        {

            EnergyEmpty();
        }


            // Update the UI values
            RefreshDisplay();
    }


    // Method for recharging the energy
    

    public GameObject EnergyFILLMarker; // if energy fills up  this Gameobject will be activated for optical effect 
    
    public void EnergyFill(float Eamount)
    {

        Energy += Eamount;
        EnergyFILLMarker.SetActive(true);          // activates the marker next to the energy display so that you can see that it is being refilled. 
                                                    
            RefreshDisplay();                 

    }




   // method for action with empty energy
        public void EnergyEmpty()
    {

            Debug.Log("Energy empty");
            // Execute the code for the action here when the energy is empty
    }






        //oxygen //O2

        public GameObject oxygenFILLMarker; // if oxygen fills up, this gameobject will be activated for optical effect 

    public void filloxygen(float betrag)    // charge oxygen O2
    {
        Oxygen += betrag;
            RefreshDisplay();

        oxygenFILLMarker.SetActive(true);  // activate the marker (visually) so that you can see it being filled with oxygen in the UI. 
                                           
        }


    public void consumingoxygen(float ammount)     // consumption O2
    {

        Oxygen -= ammount;

        // ensure that UI display the oxygen does not fall below 0
       
        Oxygen = Mathf.Max(0f, Oxygen);

            RefreshDisplay();
  
    }


    public void O2Empty()
    {
        // Execute the code for the action here if the oxygen is empty
       
    }





     //HUELL
    
    void StartHuellDamageTimer() // Timer for reset the color of image  UI
    {
        huelleDamageTimer = HULL_WARNING_DURATION;
        HullWarningText.color = Color.red;
        
        BootSideImage.color = Color.red;
    }
   




    // updates ui and display texts
    void RefreshDisplay()  // update all values in UI
    {
        if (energyDisplay != null)
        {
            energyDisplay.text = $"{Energy:F0}";  // parameter f0 gives the number of digits after the decimal point, 0 for none

            if (Energy <= 0 && !isEnergyEmpty)  // if energy is not empty and not less than = 0 
            {
                EnergyWarningText.text = "empty";       
                EnergyWarningText.color = Color.red;
                EnergyEmpty();
                isEnergyEmpty = true;
            }
            else if (Energy <= EnergyCritical)  // if energy critical
            {
                EnergyWarningText.text = "Critical";
                EnergyWarningText.color = new Color(1f, 0.5f, 0f); // color orange 
            }
            else if (Energy <= EnergyLow)     // if low 
            {
                EnergyWarningText.text = "Low";
                EnergyWarningText.color = Color.yellow;
            }
            else // display empty text
            {
                EnergyWarningText.text = "";
            }
        }



        if (OxygenDisplay != null)
        {
            OxygenDisplay.text = $"{Oxygen:F0}";

            if (Oxygen <= 0 && !isO2Empty)
            {
                O2WarningText.text = "empty";
                O2WarningText.color = Color.red;
                O2Empty();
                isO2Empty = true;
            }
            else if (Oxygen <= O2Critical)
            {
                O2WarningText.text = "Critical";
                O2WarningText.color = new Color(1f, 0.5f, 0f); // orange
            }
            else if (Oxygen <= O2Low)
            {
                O2WarningText.text = "Low";
                O2WarningText.color = Color.yellow;
            }
            else
            {
                O2WarningText.text = "";
            }
        }



        if (DamageHullDisplay != null)
        {
            DamageHullDisplay.text = $"{Hull}";

            if (Hull <= 0 && !isHuelleDestroyed)
            {
                HullWarningText.text = "destroyed";
                HullWarningText.color = Color.red;


                DamageHullDisplay.color = Color.red;






                    HullDestroyed();  //   if hull is 0  --> destroy function





                isHuelleDestroyed = true;
            }
            else if (Hull <= HullCritical && Hull > 0) // check whether the HULL is critical and not 0
            {
                HullWarningText.text = "Critical";
                HullWarningText.color = new Color(1f, 0.5f, 0f); // orange
                DamageHullDisplay.color = new Color(1f, 0.5f, 0f);
            }
            else if (Hull <= HullLow && Hull > 0)  //  check for low value
            {
                HullWarningText.text = "Low";
                HullWarningText.color = Color.yellow;
                DamageHullDisplay.color = Color.yellow;
            }
            else // display nothing
            {
                HullWarningText.text = "";
            }




        }


        if (deepDisplay != null)
        {
            // depth with minus sign for the display if below sea level
            deepDisplay.text = $"{Depth:F1} m";  // displays the depth directly, including the minus sign
        }


        // depth warnings based on the actual depth (not the absolute value)
        if (Depth <= DepthCritical)  
        {
            // warning for reach critical depth
            DepthWarningText.text = "Critical Depth!";
            DepthWarningText.color = Color.red;   // color red for critical warning
        }
        else if (Depth <= DepthWarning)  
        {
            // warning (normal depth warning )
            DepthWarningText.text = "Depth Warning!";
            DepthWarningText.color = new Color(1f, 0.5f, 0f);  // color orange für normal Warnung
        }
        else
        {
             // no warning text
            DepthWarningText.text = "";
        }



    }


    //COLLISION
    private void OnCollisionEnter(Collision collision)
    {
        // check whether the relative speed is high enough to cause damage
        
        if (collision.relativeVelocity.magnitude > minDamage)
        {

            // add damage       
            AddDamage(Mathf.RoundToInt(collision.relativeVelocity.magnitude));


            // direction of the counterforce as the opposite direction to the current speed of the ship          
            Vector3 counterforceDirection = -UbootRigid.velocity.normalized;
            
            
            // apply a fixed counterforce        
            Vector3 counterF = counterforceDirection * CounterForce;
            UbootRigid.AddForce(counterF, ForceMode.Impulse);

        }




            


             // play dsamage sound
            if (DamageSounds.Length > 0)
        {
            int randomIndex = Random.Range(0, DamageSounds.Length);  // select random clip from the array
            AudioClip selectedClip = DamageSounds[randomIndex];
            audioSource.PlayOneShot(selectedClip);  //play
        }
    }

        // add damage
    public void AddDamage(float betrag)
        {
            Hull -= betrag;

            // Ensure that the damage does not fall below 0
            
            if (Hull < 0)
            {
                Hull = 0;
            }


            StartHuellDamageTimer();


            RefreshDisplay();

            // Here you could add further logic for events when 0 damage is reached e.g HuelleDestroyed()
           
        }



        public void RepairHull (float betrag)
        {

            Hull = 100;  // repair hull


        }


        public void HullDestroyed()
        {

            Debug.Log("your Submarine Hull is destroyed");
            
             UbootRigid.useGravity = true;    // you can do anything you want if hull is destroyed (Hull = 0)    i did gravity on, you can explosion, animation , crash etc..


        }






    }

}






