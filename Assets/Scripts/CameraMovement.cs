using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] float distance = 3f;
    [SerializeField] float height = 3f;
    [SerializeField] float sensitivity = 3f;

    float yaw;
    float pitch = 20f;

    void FixedUpdate()
    {
        if (!player.gameObject.activeInHierarchy) return;
        yaw += Input.GetAxis("Mouse X") * sensitivity;
        pitch -= Input.GetAxis("Mouse Y") * sensitivity;
        pitch = Mathf.Clamp(pitch, -10f, 80f);

        Vector3 offset = Quaternion.Euler(pitch, yaw, 0) * Vector3.back * distance;
        Vector3 goal = player.position + offset;

        transform.position = Vector3.Lerp(transform.position, goal, 3 * Time.deltaTime);
        transform.LookAt(player);

        distance = 3 * player.GetComponent<PlayerMovement>().size;
    }
}
