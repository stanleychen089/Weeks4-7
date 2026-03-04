using UnityEngine;
using UnityEngine.Events;

public class ContactSensor : MonoBehaviour
{
    public SpriteRenderer hazard;
    public bool isInHazard = false;
    public UnityEvent OnEnterContactSensor; 
    public UnityEvent OnExitContactSensor;

    public UnityEvent<float> OnExitRandomNumber; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //is the player position inisde the hazard sprite renderer? 
        if(hazard.bounds.Contains(transform.position) == true)
        {
            //Y: Player has tripped the sensor
            if (isInHazard == true)
            {
                //we're still inside the hazard
            }
            else
            {
                //we just entered the hazard
                isInHazard = true;
                //player has tripped the sensor, do something 
                Debug.Log("Entered Contact Sensor!");
                OnEnterContactSensor.Invoke();
            }

        }
        //N: Player has not tripped the sensor 
        else
        {
            if (isInHazard == true)
            {
                //we just left the hazard 
                isInHazard = false;
                //player just exited the sensor, do something
                Debug.Log("Exited Contact Sensor!");
                OnExitContactSensor.Invoke();
                OnExitRandomNumber.Invoke(Random.Range(0,10)); 
            }
            else
            {
                // we're still outside the hazard; don't do anything 
            }

        } 
    }

    public void ShowNumberInConsole(float number)
    {
        Debug.Log(number); 
    }
}
