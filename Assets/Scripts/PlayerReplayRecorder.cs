using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Records player state data for reverse playback
/// </summary>
public class PlayerReplayRecorder : MonoBehaviour
{
    [System.Serializable]
    public struct PlayerState
    {
        public Vector3 position;
        public Vector2 velocity;
        public Vector3 scale; // For facing direction
        public float timestamp;
    }

    [Header("Recording Settings")]
    [Tooltip("Time between state captures (lower = smoother but more memory)")]
    public float captureInterval = 0.1f; // 10 times per second for the entire playthrough
    
    [Tooltip("If true, clears recording when loop resets (for fresh recording each loop)")]
    public bool clearOnReset = true;

    private List<PlayerState> recordedStates = new List<PlayerState>();
    private Rigidbody2D rb;
    private float timeSinceLastCapture = 0f;
    private bool isRecording = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Globals.OnReset += OnResetTriggered;
    }

    private void OnDestroy()
    {
        Globals.OnReset -= OnResetTriggered;
    }

    private void Update()
    {
        if (!isRecording)
            return;

        timeSinceLastCapture += Time.deltaTime;

        if (timeSinceLastCapture >= captureInterval)
        {
            RecordState();
            timeSinceLastCapture = 0f;
        }
    }

    private void RecordState()
    {
        PlayerState state = new PlayerState
        {
            position = transform.position,
            velocity = rb.linearVelocity,
            scale = transform.localScale,
            timestamp = Time.time
        };

        recordedStates.Add(state);
        // No limit - record the entire playthrough!
    }

    private void OnResetTriggered()
    {
        // Stop recording when reset is triggered
        isRecording = false;
    }

    public List<PlayerState> GetRecordedStates()
    {
        return new List<PlayerState>(recordedStates);
    }

    public void ClearRecording()
    {
        recordedStates.Clear();
        isRecording = true;
    }
}
