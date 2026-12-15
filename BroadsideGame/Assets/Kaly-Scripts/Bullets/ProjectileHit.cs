using UnityEngine;

public class ProjectileHit : MonoBehaviour
{
    [SerializeField] WeaponsSystem WeaponSystem;
    [SerializeField] ParticleSystem hitFX;
    int maxRange = 30;

    float rangeTimer;
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"{other.name}");
        //Instantiate(hitFX,transform.position,Quaternion.identity);

        HealthScript entityHealth = other.GetComponentInParent<HealthScript>();
        if (entityHealth != null)
        {
            if (WeaponSystem.doTEnabled)
            {
                entityHealth.CalculateDamageOverTime(WeaponSystem.DoTDuration, WeaponSystem.DoTValue);
                entityHealth.CalculatePointDamage(transform, WeaponSystem.pointDamage);
                Debug.Log(other.name + "Object has been struck with a DoT weapon");
            }
            else
            {  
                entityHealth.CalculatePointDamage(transform, WeaponSystem.pointDamage);
                Debug.Log(other.name + "Object has been struck");             
            }
            
        }
        else
        {
            Debug.Log("Entity has no collider, or is undamageable");
        }
        Destroy(gameObject);
    }

    private void Start()
    {
        rangeTimer = 0;
    }

    private void Update()
    {
        rangeTimer += Time.deltaTime;
        if (rangeTimer >= maxRange)
        {
            Destroy(gameObject);
        }
    }
}
