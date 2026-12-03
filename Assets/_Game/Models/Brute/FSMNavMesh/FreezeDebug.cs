using UnityEngine;
using UnityEngine.AI;

// TEMPORARY diagnostic: add to the bot, delete once the freeze is understood.
// Logs once when something looks wrong, then every 2 seconds a status line.
public class FreezeDebug : MonoBehaviour
{
    NavMeshAgent agent;
    Animator animator;
    float nextLog;
    bool reportedBad;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        bool bad =
            Time.timeScale == 0f || Time.deltaTime <= 0f ||
            float.IsNaN(transform.position.x) || float.IsNaN(transform.position.y) || float.IsNaN(transform.position.z) ||
            !animator.enabled || animator.speed == 0f ||
            !agent.enabled || !agent.isOnNavMesh;

        if (bad && !reportedBad)
        {
            reportedBad = true;
            Debug.LogError(Describe("PROBLEM DETECTED"));
        }
        else if (!bad) reportedBad = false;

        if (Time.unscaledTime >= nextLog)
        {
            nextLog = Time.unscaledTime + 2f;
            Debug.Log(Describe("status"));
        }
    }

    string Describe(string tag)
    {
        return $"[FreezeDebug {tag}] timeScale={Time.timeScale} dt={Time.deltaTime} pos={transform.position} " +
               $"animEnabled={animator.enabled} animSpeed={animator.speed} " +
               $"agentEnabled={agent.enabled} onNavMesh={agent.isOnNavMesh} stopped={(agent.isOnNavMesh ? agent.isStopped.ToString() : "n/a")} " +
               $"hasPath={(agent.isOnNavMesh ? agent.hasPath.ToString() : "n/a")} velocity={agent.velocity} " +
               $"MoveX={animator.GetFloat("MoveX")} MoveZ={animator.GetFloat("MoveZ")}";
    }
}
