using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody rb;
    Player player;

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


    void Update()
    {

        Vector2 input = player.Input.Movement.ReadValue<Vector2>();
        Vector3 force = new Vector3(input.y, 0, -input.x);
        rb.AddTorque(force * 5);
    }
}
