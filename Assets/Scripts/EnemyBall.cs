using UnityEngine;
using UnityEngine.AI;

public class EnemyBall : MonoBehaviour
{
    NavMeshAgent agent;

    Vector3 goal;

    float maxDistanceToCheck = 5, timerToCheck = 5;
    [SerializeField] float timerToCheckSet = 5;

    [SerializeField] LayerMask ground;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        goal = transform.position;
    }


    void Update()
    {

        if (timerToCheck > 0) timerToCheck -= Time.deltaTime;
        else
        {
            GetNewGoal();
            agent.SetDestination(goal);
            timerToCheck = timerToCheckSet * Random.Range(0.75f, 1.25f);

        }



    }
    void GetNewGoal()
    {
        for (int i = 0; i < 100; i++)
        {
            Vector3 g = FindRandomSpot();
            if (Physics.Raycast(g + Vector3.up * 2, Vector2.down, 10000, ground))
            {
                goal = g;
                return;
            }
        }
        timerToCheck = timerToCheckSet * Random.Range(0.75f, 1.25f);
        print("HEY! No goal...");
    }

    Vector3 FindRandomSpot()
    {
        float x = Random.Range(-maxDistanceToCheck, maxDistanceToCheck);
        float y = Random.Range(-maxDistanceToCheck, maxDistanceToCheck);
        Vector2 pos = new Vector3(transform.position.x + x, transform.position.y, transform.position.z + y);

        return pos;
    }
}