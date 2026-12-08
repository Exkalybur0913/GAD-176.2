using UnityEngine;

public class MissileScript : MonoBehaviour
{
    GameObject player;
    float flightSpeed = 10f;
    void Start()
    {
        player = GameObject.FindWithTag("Player");
    }

    private void Update()
    {
        if (player != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, player.transform.position, flightSpeed * Time.deltaTime);
            Vector3 direction = player.transform.position - transform.position;
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }
}
