using UnityEngine;

public class Ball : MonoBehaviour
{
    public float size = 1;

    protected virtual void Update()
    {
        if (transform.localScale.magnitude != size)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * size, Time.deltaTime);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.GetComponent<Ball>() != null)
        {
            Ball b = collision.collider.GetComponent<Ball>();

            if (b.size < size)
            {
                if (b.GetComponent<EnemyBall>() != null)
                {
                    EnemySpawner.s.OnEnemyDie(b);
                }
                else
                {
                    b.gameObject.SetActive(false);
                }
                size += b.size / 10;

            }

        }

    }
}
