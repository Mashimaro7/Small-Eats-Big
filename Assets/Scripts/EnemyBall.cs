using UnityEngine;
using UnityEngine.AI;

public class EnemyBall : Ball
{
    NavMeshAgent agent;

    Vector3 goal;

    float maxDistanceToCheck = 10, timerToCheck = 5;
    [SerializeField] float timerToCheckSet = 5;

    [SerializeField] LayerMask ground;

    Transform target;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        goal = transform.position;
        agent.SetDestination(goal);
        Material mat = new Material(GetComponent<MeshRenderer>().sharedMaterial);
        mat.color = new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f));
        GetComponent<MeshRenderer>().sharedMaterial = mat;
    }

    public void OnSpawn(float s)
    {
        size = s;
        transform.localScale = Vector3.one * s;
    }

    protected override void Update()
    {
        base.Update();

        if (target == null)
        {
            if (timerToCheck > 0) timerToCheck -= Time.deltaTime;
            else
            {
                GetNewGoal();
                agent.SetDestination(goal);
                timerToCheck = timerToCheckSet * Random.Range(0.75f, 1.25f);
            }
        }
        else
        {
            goal = target.position;
        }
        if (transform.localScale.magnitude != size)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * size, Time.deltaTime);
        }


    }

    public void ToggleChasing(Transform target)
    {
        this.target = target;
        if (target != null) print("CHASE THAT FUCKER! And the nigga's name is " + target.gameObject.name);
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

    }

    Vector3 FindRandomSpot()
    {
        float x = Random.Range(-maxDistanceToCheck, maxDistanceToCheck);
        float y = Random.Range(-maxDistanceToCheck, maxDistanceToCheck);
        Vector3 pos = new Vector3(transform.position.x + x, transform.position.y, transform.position.z + y);

        return pos;
    }
}