using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float acceleration = 1f;
    public float maxSpeed = 10f;

    public float turnSpeed = 0.5f;
    public float movementDamping = 1000f;

    public float rotationDamping = 30f;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        Vector3 moveDirection = Vector3.zero;

        if (Input.GetKey(KeyCode.W))
        {
            moveDirection += transform.up;
        }

        if (Input.GetKey(KeyCode.S))
        {
            moveDirection -= transform.up;
        }

        if (moveDirection != Vector3.zero)
        {
            Vector3 direction = moveDirection.normalized;

            float speedInDirection = Vector3.Dot(rb.linearVelocity, direction);

            if (speedInDirection < maxSpeed)
            {
                rb.AddForce(direction * acceleration, ForceMode.Acceleration);
            }
        }

        if (Input.GetKey(KeyCode.A))
        {
            rb.AddTorque(Vector3.up * -turnSpeed, ForceMode.Acceleration);
        }

        if (Input.GetKey(KeyCode.D))
        {
            rb.AddTorque(Vector3.up * turnSpeed, ForceMode.Acceleration);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
