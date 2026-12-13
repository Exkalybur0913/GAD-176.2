using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using static UnityEngine.GraphicsBuffer;

public class AstroidScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Transform shipTargetRed;
    private float targetDirectionSave;
    private bool followDisenage = false;
    private Vector3 disenagePosition;

    public float speed = 5f;

    public UnityEvent affectHealthMeteor;
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        //transform.GetComponent<Rigidbody>().AddForce(Vector3.forward * 10f, ForceMode.Impulse);
        if (shipTargetRed != null && followDisenage == false){ //will run if not null and follow isnt disengaged
            float step = speed * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, shipTargetRed.position, step);
            StartCoroutine(followCancel()); //stars corotuine to move to second object
            
        }
        if (shipTargetRed != null && followDisenage == true)
        {
            float step = speed * Time.deltaTime;
            transform.position += disenagePosition * speed * Time.deltaTime;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        affectHealthMeteor.Invoke();
    }

    IEnumerator followCancel()
    {
        yield return new WaitForSeconds(2f);
        Vector3 targetDirectionSave = new Vector3(shipTargetRed.position.x, shipTargetRed.position.y, shipTargetRed.position.z);
        disenagePosition = targetDirectionSave - transform.position;
        followDisenage = true;
    }

}
