using UnityEngine;
using UnityEngine.AI;

public class Chaser : MonoBehaviour
{
    NavMeshAgent myAgent;

    [SerializeField]
    Transform targetTransform;

    [Header("AI Vision Settings")]
    [SerializeField]
    float visionRange = 10f;

    private Vector3 originalPosition;

    private void Awake()
    {
        myAgent = GetComponent<NavMeshAgent>();

        originalPosition = transform.position;  // Store the original position of the chaser.
    }

    private void Update()
    {
        if (myAgent != null && targetTransform != null)
        {

            float distanceToPlayer = Vector3.Distance(transform.position, targetTransform.position);

            if (distanceToPlayer <= visionRange)
            {
                myAgent.SetDestination(targetTransform.position);
            }
            else
            {
                myAgent.SetDestination(originalPosition);
            }
        }
    }
}