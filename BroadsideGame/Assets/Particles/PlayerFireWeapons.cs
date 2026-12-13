using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerFireWeapons : MonoBehaviour
{
    [SerializeField] float reloadTimer;
    [SerializeField] float reloadPeriod;

    [SerializeField] Transform firingPort;


    [SerializeField] GameObject macCannonRound;
    bool canFire;

    [SerializeField] PlayerEnergy playerEnergy;

    [SerializeField] public int energyConsumptionPershot;

    void Start()
    {
        energyConsumptionPershot = 10;
        playerEnergy = gameObject.GetComponent<PlayerEnergy>();
        canFire = false;
        reloadTimer = 0f;
    }
    void Update()
    {
        FireWeapons();
        reloadTimer += Time.deltaTime;
        if ((reloadTimer >= reloadPeriod) && (playerEnergy.currentEnergy >= energyConsumptionPershot))
        {
            canFire = true;
        }
        else
        {
            canFire = false;
        }
    }

    void FireWeapons()
    {
        if (canFire)
        {
            if (Keyboard.current.upArrowKey.wasPressedThisFrame)
            {
                GameObject round = Instantiate(macCannonRound, firingPort.position, firingPort.rotation);

                Vector3 direction = (transform.up);

                round.GetComponent<Rigidbody>().linearVelocity = direction * 2.5f;

                playerEnergy.currentEnergy -= energyConsumptionPershot;

                reloadTimer = 0f;
            }
        }
    }
}
