using UnityEngine;
using UnityEngine.AI;

public class FollowTarget : MonoBehaviour
{
    public Transform target;
    public float stoppingDistance = 1.5f;
    public float updateRate = 0.1f;

    private NavMeshAgent agent;
    private float timer;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.stoppingDistance = stoppingDistance;
    }

    void Update()
    {
        if (!target) return;

        timer += Time.deltaTime;

        if (timer >= updateRate)
        {
            agent.SetDestination(target.position);
            timer = 0f;
        }
    }
}