using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal.Internal;
using UnityEngine.UI;


public class HealthScript : MonoBehaviour, IKillable
{
    public Slider healthUI;
    public Slider shieldUI;

    bool dead;
    public float integrity;
    public float shields;
    public float shieldRechargeRate = 10f;
    public float energyDrainPerSecond = 2f;
    [SerializeField] float maxIntegrity = 250;
    [SerializeField] float maxShields = 150;
    [SerializeField] float DoTRate;
    [SerializeField] Transform frontFire;
    [SerializeField] Transform rearFire;
    [SerializeField] Transform sideFire;
    [SerializeField] GameObject infernoRound;
    [SerializeField] GameObject macCannonRound;
    bool debugEnabled;
    [SerializeField] PlayerEnergy playerEnergy;


    [SerializeField] private int shieldEnergyCostPerKeyPress;
    [SerializeField]private int ShieldRegenPerKeypress;
    
    

    private float armorType;
    private float mediumArmor = 0.75f;
    [SerializeField] ParticleSystem deathExplosion;
    [SerializeField] private HealthScript playerHealth;
    [SerializeField] private float rainDamageDuration = 3f;
    [SerializeField] private float rainDamageValue = 5f;

    private bool wasRaining;



    void Start() /*will definitely be an overrided class for different health values based on armor type. Heavy will get more health,
                            more shields and a lower armorType value. May also contain other overrided things like some ships starting at different shield percentages                            
                           */
    {
        dead = false;
        InitialiseHealth();
        debugEnabled = false;


        if (playerEnergy == null)
        {
            Debug.Log("Sum missing bro");
        }

        if (gameObject.tag == "Player")
        {
            healthUI.maxValue = maxIntegrity;
            shieldUI.maxValue = maxShields;
            playerEnergy = gameObject.GetComponent<PlayerEnergy>();
        }

        else
        {
            return;
        }
    }

    private void HandleWeather()
    {
        bool isRaining = WeatherManager.Instance.getIsRainPlaying();

        // Only trigger when rain starts
        if (isRaining && !wasRaining)
        {
            playerHealth.CalculateDamageOverTime(
                rainDamageDuration,
                rainDamageValue
            );
        }

        wasRaining = isRaining;
    }

    private void OnEnable()
    {
        if (WeatherManager.Instance != null)
        {
            WeatherManager.Instance.weatherChange.AddListener(HandleWeather);
        }
    }

    private void OnDisable()
    {
        if (WeatherManager.Instance != null)
        {
            WeatherManager.Instance.weatherChange.RemoveListener(HandleWeather);
        }
    }

    protected virtual void InitialiseHealth()
    {
        integrity = maxIntegrity;
        shields = maxShields;
        armorType = mediumArmor;
    }
    
    public void CalculatePointDamage(Transform damageSourceDirection, float baseDamage)
    {
        if (shields > 0)
        {
            TakePointDamage(baseDamage);
            Debug.Log($"Player has taken {baseDamage} damage to shields");
        }
        else if (shields <= 0)
        {
            Vector3 myForward = transform.forward;
            myForward.y = 0f;
            myForward.Normalize();
            Vector3 myPosition = transform.position;
            Vector3 directionToAttacker =
                damageSourceDirection.position - myPosition;

            directionToAttacker.y = 0f;
            directionToAttacker.Normalize();



            float dot = Vector3.Dot(myForward, directionToAttacker);

            float multiplier;

            if (dot >= 0.5f)
            {
                multiplier = 0.75f;
            }
            else if (dot <= -0.5f)
            {
                multiplier = 1.5f;
            }
            else
            {
                multiplier = 1.0f;
            }

            float finalDamage = (baseDamage * armorType) * multiplier;

            TakePointDamage(finalDamage);

            Debug.Log($"Base damage: {finalDamage}, " +
                      $"Multiplier: {multiplier}, " +
                      $"Final damage: {finalDamage} straight to health");
        }
    }

    public void CalculateDamageOverTime(float baseDuration, float DoT)
    {
        float finalDoT = DoT * armorType;
        if (shields > 0)
        {
            shields -= finalDoT;         
        }
        else
        {
            Debug.Log($"Shields DOWN!!");
            StartCoroutine(TakeDamageOverTime(baseDuration, finalDoT));
        }
    }

    void TakePointDamage(float finalPointDamage)
    {
        if (shields > 0)
        {
            shields -= finalPointDamage;
        }
        else
        {
            Debug.Log($"Shields DOWN!!");
            float critChance = Random.Range(0, integrity);
            if (critChance < 20)
            {
                integrity -= finalPointDamage * 1.25f;
                if (integrity <= 0)
                {
                    Die();
                }
            }
            else
            {
                integrity -= finalPointDamage;
                if (integrity <= 0)
                {
                    Die();
                }
            }
        }
    }

    IEnumerator TakeDamageOverTime(float duration, float damagePerTick)
    {
        Debug.Log($"DoT started: {damagePerTick} damage every {DoTRate}s for {duration}s");

        float elapsedTime = 0f;

        while (elapsedTime < duration && !dead)
        {
            integrity -= damagePerTick;

            Debug.Log($"DoT tick! Integrity remaining: {integrity}");

            if (integrity <= 0)
            {
                integrity = 0;
                Die();
                yield break;
            }

            yield return new WaitForSeconds(DoTRate);
            elapsedTime += DoTRate;
        }

        Debug.Log("DoT ended.");
    }
    public void Die()
    {
        if (dead) return;
        dead = true;
        StopAllCoroutines();
        Debug.Log($"{gameObject.name} IS DIE LMAO");
        Destroy(gameObject);
    }

    void ShieldRecharge(int regenAmount, int energyCost)
    {
        if (playerEnergy.currentEnergy >= energyCost)
        {
            shields += regenAmount;
            playerEnergy.currentEnergy -= energyCost;
        }
        else
        {
            if (debugEnabled)
            {
                Debug.Log($"EnergyDrained");
            }       
        }
    }    

    void InputHandler()
    {
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            ShieldRecharge(ShieldRegenPerKeypress, shieldEnergyCostPerKeyPress);
        }

        if (Keyboard.current.insertKey.isPressed)
        {
            debugEnabled = !debugEnabled;
        }
    }
    void Update()
    {

        if (shields <= 0)
        {
            shields = 0;
        }    
        if (gameObject.tag == "Player")
        {
            Debug.Log($"Health: {integrity}, Shields: {shields}");
            healthUI.value = integrity;
            shieldUI.value = shields;
            InputHandler();
        }

        else
        {
            return;
        }
    }
}
