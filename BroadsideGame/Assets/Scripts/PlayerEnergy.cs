using UnityEngine;
<<<<<<< HEAD
using UnityEngine.UI;
public class PlayerEnergy : MonoBehaviour
{
    public Slider playerEnergy; //FOR PLAYER ENERGY UI

    private int maxEnergy = 100;
    private int currentEnergy;
=======

public class PlayerEnergy : MonoBehaviour
{
    //public Slider playerEnergy; FOR PLAYER ENERGY UI

    private int maxEnergy = 100;
    public int currentEnergy;
>>>>>>> aacb0a8b6646ed02b804c83b2989777fb5c17b6e

    public static PlayerEnergy instance;

    private void Awake()
    {
        instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentEnergy = maxEnergy;
<<<<<<< HEAD
        playerEnergy.maxValue = maxEnergy;
        playerEnergy.value = maxEnergy;
=======
        //playerEnergy.maxValue = maxEnergy;
        //playerEnergy.value = maxEnergy;
>>>>>>> aacb0a8b6646ed02b804c83b2989777fb5c17b6e
    }

    public void UseEnergy(int amount)
    {
        if (currentEnergy - amount >= 0)
        {
            currentEnergy -= amount;
<<<<<<< HEAD
            playerEnergy.value = currentEnergy;
=======
            //playerEnergy.value = currentEnergy;
>>>>>>> aacb0a8b6646ed02b804c83b2989777fb5c17b6e
        }
        else
        {
            Debug.Log($"You are out of Energy!");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
