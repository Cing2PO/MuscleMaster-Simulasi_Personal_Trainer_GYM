using UnityEngine;
using UnityEngine.AI;
using System.Collections;

[RequireComponent(typeof(NavMeshAgent))]
public class ClientAI : MonoBehaviour
{
    public float moveRadius = 2f;
    public float idleTimeMin = 2f;
    public float idleTimeMax = 5f;

    private NavMeshAgent agent;
    private Vector3 startPosition;
    private bool isPausedByPlayer = false;

    public float walkSpeed = 0.8f;
    public float rotationSpeed = 120f;
    public float acceleration = 4f;
    public float stopDistance = 3f;

    private Transform player;

    private Animator animator;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        startPosition = transform.position;
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        agent.speed = walkSpeed;
        agent.angularSpeed = rotationSpeed;
        agent.acceleration = acceleration;

        StartCoroutine(RandomMovementRoutine());
    }

    private IEnumerator RandomMovementRoutine()
    {
        while (true)
        {
            if (isPausedByPlayer)
            {
                yield return null;
                continue;
            }

            float idle = Random.Range(idleTimeMin, idleTimeMax);
            yield return new WaitForSeconds(idle);

            Vector3 point = GetRandomPointAround(startPosition, moveRadius);
            agent.SetDestination(point);

            while ((agent.pathPending || agent.remainingDistance > 0.2f) && !isPausedByPlayer)
                yield return null;
        }
    }

    private void Update()
    {
        if (player != null)
        {
            float dist = Vector3.Distance(transform.position, player.position);
            if (dist < stopDistance)
            {
                if (!isPausedByPlayer)
                {
                    StopMovement();
                    isPausedByPlayer = true;
                    
                }
            }
            else
            {
                if (isPausedByPlayer)
                {
                    ResumeMovement();
                    isPausedByPlayer = false;
                    
                }
            }
        }

        // update animator speed param if exists
        if (animator != null && agent != null)
        {
            float speedPercent = agent.velocity.magnitude / Mathf.Max(0.0001f, walkSpeed);
            animator.SetFloat("Speed", speedPercent);
        }
    }

    Vector3 GetRandomPointAround(Vector3 center, float radius)
    {
        Vector2 r = Random.insideUnitCircle * radius;
        Vector3 p = new Vector3(center.x + r.x, center.y, center.z + r.y);
        NavMeshHit hit;
        if (NavMesh.SamplePosition(p, out hit, 1f, NavMesh.AllAreas)) return hit.position;
        return center;
    }

    public void StopMovement()
    {
        if (agent != null)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }
    }

    public void ResumeMovement()
    {
        if (agent != null)
        {
            agent.isStopped = false;
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(Application.isPlaying ? startPosition : transform.position, moveRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, stopDistance);
    }
#endif
}
