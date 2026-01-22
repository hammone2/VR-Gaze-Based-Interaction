using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class AICharacterControl : MonoBehaviour
{
    public Transform target;              // Target to follow
    public float stoppingDistance = 1.5f; // Distance to stop near target
    public float rotationSpeed = 8f;      // How fast the AI rotates

    private NavMeshAgent agent;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        // Let us control rotation manually
        agent.updateRotation = false;
        agent.stoppingDistance = stoppingDistance;
    }

    void Update()
    {
        if (target == null)
            return;

        float distance = Vector3.Distance(transform.position, target.position);

        // Move toward target if not close enough
        if (distance > stoppingDistance)
        {
            agent.isStopped = false;
            agent.SetDestination(target.position);
        }
        else
        {
            agent.isStopped = true;
        }

        RotateTowardsMovement();
    }

    void RotateTowardsMovement()
    {
        Vector3 velocity = agent.velocity;

        if (velocity.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(velocity.normalized);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }
}

