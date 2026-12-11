using UnityEngine;

public class DetectionTrigger : MonoBehaviour
{
    [SerializeField] EnemyBall enemy;
    private void OnTriggerEnter(Collider collision)
    {
        print("He collided to me");
        if (collision.GetComponent<Ball>() != null && (collision.GetComponent<Ball>().size < enemy.size))
        {
            enemy.ToggleChasing(collision.transform);
        }

    }

    private void OnTriggerExit(Collider collision)
    {
        enemy.ToggleChasing(null);
    }
}
