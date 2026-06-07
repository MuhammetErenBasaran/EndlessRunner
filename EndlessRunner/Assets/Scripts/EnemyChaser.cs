using UnityEngine;
using UnityEngine.AI;

public class EnemyChaser : MonoBehaviour
{
    public Transform player;
    private NavMeshAgent agent;
    private TrackManager trackManager;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        trackManager = FindFirstObjectByType<TrackManager>();
    }

    void Update()
    {
        if (player == null) return;
        if (!player.GetComponent<PlayerController>().isAlive)
        {
            agent.isStopped = true;
            return;
        }

        // TrackManager'dan hızı al, enemy aynı hızda koşsun
        if (trackManager != null)
            agent.speed = trackManager.GetSpeed();

        // Oyuncuyu takip et
        agent.SetDestination(player.position);

        // ✅ RayCast — oyuncuyu görüyor mu
        RaycastHit hit;
        Vector3 direction = (player.position - transform.position).normalized;
        Physics.Raycast(transform.position, direction, out hit, 100f);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerController>()?.Die();
        }
    }
}