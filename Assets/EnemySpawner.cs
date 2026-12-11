using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] int maxEnemies = 100;

    List<Ball> enemies = new List<Ball>();
    [SerializeField] EnemyBall enemyPrefab;

    float timer = 1;
    [SerializeField] Transform levelPlane;

    [SerializeField] PlayerMovement player;

    [SerializeField] Vector2 sizeRange = new Vector2(0.5f, 10);

    public static EnemySpawner s;


    private void Awake()
    {
        s = this;
    }
    void Start()
    {
        SpawnInitialEnemies();
    }

    void SpawnInitialEnemies()
    {
        for (int i = 0; i < maxEnemies; i++)
        {
            SpawnEnemy();
        }
    }

    private void Update()
    {
        if (enemies.Count < maxEnemies)
        {
            if (timer > 0)
            {
                timer -= Time.deltaTime;
            }
            else
            {

                for (int i = 0; i < 500; i++)
                {

                    if (SpawnEnemy()) break;

                }
                timer = 1;
            }
        }
    }


    public void OnEnemyDie(Ball ball)
    {
        ball.gameObject.SetActive(false);
        enemies.Remove(ball);
    }

    public bool SpawnEnemy()
    {
        Vector3 pos = new Vector3(Random.Range(-1f, 1f) * levelPlane.localScale.x * 5, 500, Random.Range(-1f, 1f) * levelPlane.localScale.z * 5);

        Ray ray = new Ray(pos, Vector3.down);

        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            float distance = Vector3.Distance(player.transform.position, hit.point);

            float distanceFromOtherEnemies = 100;

            for (int i = 0; i < enemies.Count; i++)
            {
                if (Vector3.Distance(enemies[i].transform.position, hit.point) < distanceFromOtherEnemies) distanceFromOtherEnemies = Vector3.Distance(enemies[i].transform.position, hit.point);
            }

            float size = Random.Range(sizeRange.x, sizeRange.y);
            if (distance > 5 && distanceFromOtherEnemies > 3)
            {
                EnemyBall e = Instantiate(enemyPrefab);
                e.transform.position = hit.point;

                enemies.Add(e);

                e.OnSpawn(size);
                e.name = "Ball " + enemies.Count;
                return true;
            }
        }
        return false;

    }
}
