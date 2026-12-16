using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float acceleration = 1f;
    public float maxSpeed = 10f;

    public float turnSpeed = 0.5f;
    public float movementDamping = 1000f;

    public float rotationDamping = 30f;

    private Rigidbody rb;

    [SerializeField] PlayerStamina playerStamina;

    [SerializeField] private Rigidbody playerRb;

    [SerializeField] private float windForce = 2f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        Vector3 moveDirection = Vector3.zero;

        if (Keyboard.current.wKey.isPressed)
        {
            moveDirection += transform.up;
        }

        if (Keyboard.current.sKey.isPressed)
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

        if (Keyboard.current.aKey.isPressed)
        {
            rb.AddTorque(Vector3.up * -turnSpeed, ForceMode.Acceleration);
        }

        if (Keyboard.current.dKey.isPressed)
        {
            rb.AddTorque(Vector3.up * turnSpeed, ForceMode.Acceleration);
        }

        if (Keyboard.current.shiftKey.isPressed)
        {
            if (playerStamina.currentStamina <= 0)
            {
                acceleration = 10f;
                playerStamina.UseStamina(1f);
            }

            else
            {
                acceleration = 1f;
            }
        }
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

        private void HandleWeather()
        {
            if (WeatherManager.Instance.getIsWindLeftPlaying())
            {
                ApplyWind(Vector3.back);
            }
            else if (WeatherManager.Instance.getIsWindRightPlaying())
            {
                ApplyWind(Vector3.forward);
            }
        }

        private void ApplyWind(Vector3 direction)
        {
            if (playerRb == null)
                return;

            playerRb.AddForce(direction * windForce, ForceMode.Force);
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
