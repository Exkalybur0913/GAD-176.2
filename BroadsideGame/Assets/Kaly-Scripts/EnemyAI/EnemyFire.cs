using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyFire : MonoBehaviour
{
    GameObject playerObject;
    [SerializeField] GameObject missileObject;

    float timer;
    [SerializeField] float reloadPeriod;
    bool playerFound;
    int detectionRange = 100;
    [SerializeField] Transform weaponSpawnPosition;
    void Start()
    {
        timer = 10;
        playerFound = false;
        
    }

    private void Update()
    {    
        timer += Time.time;
        FireWeapon(missileObject);
        TrackPlayer();
    }

    void TrackPlayer()
    {
        playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerObject.transform.position);

            if (distanceToPlayer < detectionRange)
            {
                playerFound = true;
            }

            else
            {
                playerFound= false;
            }
        }
    }
    void FireWeapon(GameObject weapon)
    {
        if (playerFound && timer >= reloadPeriod)
        {
            Instantiate(weapon, weaponSpawnPosition.position, Quaternion.identity);
            timer = 0;
        }
    }
}
