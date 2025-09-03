using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class AIStateController : MonoBehaviour
{
    public enum AIState { Wander, Chase }
    public AIState currentState = AIState.Wander;

    [Header("References")]
    public Transform[] waypoints;
    public Transform player;
    private NavMeshAgent agent;

    [Header("Wander Settings")]
    public float waypointWaitTime = 2f;
    private int currentWaypointIndex = 0;
    private bool isWaiting = false;

    [Header("Chase Settings")]
    public float detectionRadius = 12f;   // how far AI can detect player
    public float loseSightTime = 3f;      // wait time before going back to wander
    private float lostPlayerTimer = 0f;

    [Header("Agent Settings")]
    public float updatePathRate = 0.2f; // update path every 0.2s instead of every frame
    private float pathUpdateTimer = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.stoppingDistance = 0.2f;
        agent.autoBraking = true;
        agent.updateRotation = true;

        if (waypoints.Length > 0)
        {
            agent.SetDestination(waypoints[currentWaypointIndex].position);
        }
    }

    void Update()
    {
        switch (currentState)
        {
            case AIState.Wander:
                WanderState();
                break;
            case AIState.Chase:
                ChaseState();
                break;
        }
    }

    void WanderState()
    {
        if (waypoints.Length == 0) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        if (distanceToPlayer < detectionRadius)
        {
            currentState = AIState.Chase;
            lostPlayerTimer = 0f;
            return;
        }

        // If reached waypoint
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance && !isWaiting)
        {
            StartCoroutine(WaitAtWaypoint());
        }
    }

    IEnumerator WaitAtWaypoint()
    {
        isWaiting = true;
        yield return new WaitForSeconds(waypointWaitTime);

        currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        agent.SetDestination(waypoints[currentWaypointIndex].position);

        isWaiting = false;
    }

    void ChaseState()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRadius)
        {
            lostPlayerTimer = 0f;

            // Update destination less frequently for stability
            pathUpdateTimer -= Time.deltaTime;
            if (pathUpdateTimer <= 0f)
            {
                agent.SetDestination(player.position);
                pathUpdateTimer = updatePathRate;
            }
        }
        else
        {
            lostPlayerTimer += Time.deltaTime;
            if (lostPlayerTimer >= loseSightTime)
            {
                currentState = AIState.Wander;
                agent.SetDestination(waypoints[currentWaypointIndex].position);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
