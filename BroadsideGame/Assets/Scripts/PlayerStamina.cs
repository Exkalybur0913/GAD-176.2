using UnityEngine;
<<<<<<< HEAD
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;
public class PlayerStamina : MonoBehaviour
{
    public Slider playerStamina; //FOR STAMINA UI OF THE PLAYER

    private int maxStamina = 100;
    [SerializeField] private int currentStamina;
=======

public class PlayerStamina : MonoBehaviour
{
    //public Slider playerStamina; FOR STAMINA UI OF THE PLAYER

    private int maxStamina = 100;
    private int currentStamina;
>>>>>>> aacb0a8b6646ed02b804c83b2989777fb5c17b6e
    private float regenerateStamina = 1f;
    private float regenerationTimer;

    public static PlayerStamina instance;

    private void Awake()
    {
        instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentStamina = maxStamina;
<<<<<<< HEAD
        playerStamina.maxValue = maxStamina;
        playerStamina.value = maxStamina;
        
        RegenStamina();
=======
        //playerStamina.maxValue = maxStamina;
        //playerStamina.value = maxStamina;
        
>>>>>>> aacb0a8b6646ed02b804c83b2989777fb5c17b6e
    }

    public void UseStamina(int amount)
    {
        if (currentStamina - amount >= 0)
        {
            currentStamina -= amount;
<<<<<<< HEAD
            playerStamina.value = currentStamina;
=======
            //playerStamina.value = currentStamina;
>>>>>>> aacb0a8b6646ed02b804c83b2989777fb5c17b6e
        }
        else
        {
            Debug.Log($"You are out of Stamina!");
        }


    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
<<<<<<< HEAD
    
    //Stamina regeneration for the player
    IEnumerator RegenStamina()
    {
        int staminaPerSec = 1;
        float staminaRate = 1;
        while (currentStamina<maxStamina)
        {
            currentStamina += staminaPerSec;
                Debug.Log($"Player regened {staminaPerSec} stamina this second");

            if (currentStamina >= maxStamina)
=======
    /*
    void RegenStam()
    {
        float staminaPerSec = 10
        float staminaRate = 1
        while (currentStamina<maxStamina)
        {
            currentStamina += staminaPerSec
                Debug.Log($"Player regened {staminaPerSec} stamina this second")

            if (currentStamina > = maxStamina)
>>>>>>> aacb0a8b6646ed02b804c83b2989777fb5c17b6e
            {
                currentStamina = maxStamina;
                yield break;
            }

yield return new WaitForSeconds(staminaRate);
        }
    }
<<<<<<< HEAD
    
=======
    */
>>>>>>> aacb0a8b6646ed02b804c83b2989777fb5c17b6e
    // Update is called once per frame
    void Update()
    {
        
    }
}
