using UnityEngine;

// On-rails camera with two modes:
// - FollowTarget: smoothly follows a target with an offset
// - WaypointPath: travels along an array of waypoints at a fixed speed
public class OnRailsCamera : MonoBehaviour
{
    public enum Mode { FollowTarget, WaypointPath }

    [Header("General")]
    public Mode mode = Mode.FollowTarget;
    public bool lookAtTarget = false;

    [Header("Follow Target")]
    public Transform target;
    public Vector3 offset = new Vector3(0f, 5f, -10f);
    [Tooltip("Higher value -> snappier following")]
    public float smoothSpeed = 5f;

    [Header("Waypoint Path")]
    public Transform[] waypoints;
    [Tooltip("Speed along the path in world units/sec")]
    public float pathSpeed = 5f;
    public bool loopPath = true;
    [Tooltip("Distance to waypoint to consider it reached")]
    public float waypointThreshold = 0.1f;

    int currentWaypoint = 0;

    // Coroutine handling for smooth interpolation between waypoints
    Coroutine pathCoroutine;

    void Reset()
    {
        // sensible defaults
        smoothSpeed = 5f;
        pathSpeed = 5f;
        offset = new Vector3(0f, 5f, -10f);
    }

    void Start()
    {
        // initialize current waypoint index
        if (waypoints != null && waypoints.Length > 0)
            currentWaypoint = 0;

        // If starting in waypoint mode, start coroutine
        if (mode == Mode.WaypointPath && waypoints != null && waypoints.Length > 0)
            pathCoroutine = StartCoroutine(MoveAlongPath());
    }

    void OnDisable()
    {
        if (pathCoroutine != null)
        {
            StopCoroutine(pathCoroutine);
            pathCoroutine = null;
        }
    }

    void Update()
    {
        // Manage coroutine when switching modes at runtime
        if (mode == Mode.WaypointPath)
        {
            if (pathCoroutine == null && waypoints != null && waypoints.Length > 0)
                pathCoroutine = StartCoroutine(MoveAlongPath());
        }
        else
        {
            if (pathCoroutine != null)
            {
                StopCoroutine(pathCoroutine);
                pathCoroutine = null;
            }

            // Follow target behavior
            if (mode == Mode.FollowTarget)
            {
                if (target == null) return;
                Vector3 desiredPos = target.position + offset;
                transform.position = Vector3.Lerp(transform.position, desiredPos, 1f - Mathf.Exp(-smoothSpeed * Time.deltaTime));
                if (lookAtTarget)
                    transform.LookAt(target.position);
            }
        }
    }

    System.Collections.IEnumerator MoveAlongPath()
    {
        // If no waypoints, exit
        if (waypoints == null || waypoints.Length == 0)
            yield break;

        // Ensure a safe speed
        float safeSpeed = Mathf.Max(0.0001f, pathSpeed);

        // Start from currentWaypoint index
        while (true)
        {
            Transform startWp = waypoints[currentWaypoint];
            if (startWp == null) yield break;

            int nextIndex = currentWaypoint + 1;
            if (nextIndex >= waypoints.Length)
            {
                if (loopPath) nextIndex = 0;
                else yield break; // reached end and not looping
            }

            Transform endWp = waypoints[nextIndex];
            if (endWp == null) yield break;

            // Use the waypoint transforms' world positions as fixed endpoints.
            Vector3 startPos = startWp.position;
            Vector3 targetPos = endWp.position;

            // If the camera is far from the start waypoint (e.g. initial placement), snap it to avoid chasing a moving target
            if (Vector3.Distance(transform.position, startPos) > Mathf.Max(0.01f, waypointThreshold * 10f))
            {
                transform.position = startPos;
            }

            float distance = Vector3.Distance(startPos, targetPos);
            float duration = distance / safeSpeed;
            // handle very small distances
            if (duration <= 0f)
            {
                transform.position = targetPos;
            }
            else
            {
                float elapsed = 0f;
                // Interpolate using SmoothStep for ease-in/out
                while (elapsed < duration)
                {
                    elapsed += Time.deltaTime;
                    float t = Mathf.Clamp01(elapsed / duration);
                    float smoothT = Mathf.SmoothStep(0f, 1f, t);
                    transform.position = Vector3.Lerp(startPos, targetPos, smoothT);

                    if (lookAtTarget)
                    {
                        // Smoothly rotate toward movement direction
                        Vector3 dir = (targetPos - transform.position);
                        if (dir.sqrMagnitude > 0.0001f)
                        {
                            Quaternion desiredRot = Quaternion.LookRotation(dir.normalized, Vector3.up);
                            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, 8f * Time.deltaTime);
                        }
                    }

                    yield return null;
                }

                // ensure exact placement at target
                transform.position = targetPos;
            }

            // Advance waypoint index
            currentWaypoint = nextIndex;

            // Optional small wait at waypoint could be added here
            yield return null;
        }
    }

    void OnDrawGizmos()
    {
        // draw offset ray to target in FollowTarget mode for convenience
        if (mode == Mode.FollowTarget && target != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(target.position, target.position + offset);
            Gizmos.DrawWireSphere(target.position + offset, 0.2f);
        }

        // draw path gizmos
        if (waypoints != null && waypoints.Length > 0)
        {
            Gizmos.color = Color.yellow;
            for (int i = 0; i < waypoints.Length; i++)
            {
                if (waypoints[i] == null) continue;
                Gizmos.DrawWireSphere(waypoints[i].position, 0.15f);
                if (i + 1 < waypoints.Length && waypoints[i + 1] != null)
                    Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
                else if (loopPath && i + 1 >= waypoints.Length && waypoints[0] != null)
                    Gizmos.DrawLine(waypoints[i].position, waypoints[0].position);
            }

            // highlight current waypoint in play mode
            #if UNITY_EDITOR
            if (Application.isPlaying && currentWaypoint >= 0 && currentWaypoint < waypoints.Length && waypoints[currentWaypoint] != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawSphere(waypoints[currentWaypoint].position, 0.2f);
            }
            #endif
        }
    }
}
