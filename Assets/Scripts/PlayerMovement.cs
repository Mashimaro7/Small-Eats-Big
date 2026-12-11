using UnityEngine;

public class PlayerMovement : Ball
{
    Rigidbody rb;
    Player player;

    bool dead;

    [SerializeField] float speed = 2, maxSpeed = 15, accelSpeed = 5, turnSpeed = 5;
    float currentSpeed;

    Vector2 currentDirection;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        player = new Player();
        player.Enable();
    }
    private void OnEnable()
    {
        player.Enable();
    }

    void FixedUpdate()
    {
        Vector2 input = player.Input.Movement.ReadValue<Vector2>();
        currentDirection = Vector2.Lerp(currentDirection, input, turnSpeed * Time.deltaTime);
        Transform cameraTransform = Camera.main.transform;

        Vector3 forward = cameraTransform.forward;
        forward.y = 0;
        forward.Normalize();

        Vector3 right = cameraTransform.right;
        right.y = 0;
        right.Normalize();

        Vector3 direction = (forward * currentDirection.y + right * currentDirection.x).normalized;


        currentSpeed = Mathf.MoveTowards(currentSpeed, input.magnitude * (speed), accelSpeed * Time.deltaTime);
        Vector3 force = new Vector3(direction.x, 0, direction.z) * Time.deltaTime * currentSpeed;

        rb.MovePosition(transform.position + force * currentSpeed);

    }

    private void OnDisable()
    {
        GameManager.instance.OnPlayerDeath();
    }


}
