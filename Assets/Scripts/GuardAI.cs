using UnityEngine;
using UnityEngine.AI;

public class GuardAI : MonoBehaviour
{
    public Transform player;
    public Vector3[] patrolPoints;
    public float patrolSpeed = 2.5f;
    public float chaseSpeed = 3.5f;
    public float viewDistance = 6f;
    public float viewAngle = 120f;
    public float loseDistance = 9f;

    private NavMeshAgent agent;
    private int nextPoint;
    private bool chasing;

    public bool IsChasing => chasing;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        GoToNextPoint();
    }

    void Update()
    {
        if (agent.isStopped) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (!chasing && CanSeePlayer(distance))
        {
            chasing = true;
        }
        else if (chasing && distance > loseDistance)
        {
            chasing = false;
            GoToNextPoint();
        }

        if (chasing)
        {
            agent.speed = chaseSpeed;
            agent.SetDestination(player.position);
        }
        else if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            GoToNextPoint();
        }
    }

    bool CanSeePlayer(float distance)
    {
        if (distance > viewDistance) return false;

        Vector3 eye = transform.position + Vector3.up * 0.5f;
        Vector3 toPlayer = player.position - eye;
        Vector3 flat = new Vector3(toPlayer.x, 0f, toPlayer.z);
        if (Vector3.Angle(transform.forward, flat) > viewAngle * 0.5f) return false;

        return Physics.Raycast(eye, toPlayer.normalized, out RaycastHit hit, viewDistance,
                   Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
               && hit.transform == player;
    }

    void GoToNextPoint()
    {
        agent.speed = patrolSpeed;
        agent.SetDestination(patrolPoints[nextPoint]);
        nextPoint = (nextPoint + 1) % patrolPoints.Length;
    }

    public void Stop()
    {
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
    }
}
