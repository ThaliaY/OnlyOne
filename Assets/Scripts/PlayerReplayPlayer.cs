using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

/// <summary>
/// Plays back recorded player states in reverse
/// </summary>
public class PlayerReplayPlayer : MonoBehaviour
{
    [Header("Playback Settings")]
    [Tooltip("Total duration for the entire reverse playback in seconds. Should be less than or equal to Globals.wait")]
    public float playbackDuration = 8f; // Play the entire recording in 8 seconds (leaves 2 sec buffer before reset completes)
    
    [Header("Camera Settings")]
    [Tooltip("Optional: Camera to add screen distortion effect")]
    public Camera mainCamera;
    
    [Tooltip("Cinemachine dolly component (if using Cinemachine)")]
    public CinemachineSplineDolly cinemachineDolly;
    
    [Tooltip("Damping value to use during playback for smooth camera follow")]
    public Vector3 playbackDamping = new Vector3(0.5f, 0, 0);
    
    private Vector3 originalDamping;
    private bool hadDampingEnabled = false;
    private PlayerReplayRecorder recorder;
    private Rigidbody2D rb;
    private PlayerInput playerInput;
    private Animator animator;
    private bool isPlayingBack = false;

    private void Awake()
    {
        recorder = GetComponent<PlayerReplayRecorder>();
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
        animator = GetComponent<Animator>();
        
        Globals.OnReset += OnResetTriggered;
    }

    private void OnDestroy()
    {
        Globals.OnReset -= OnResetTriggered;
    }

    private void OnResetTriggered()
    {
        SceneManager.LoadScene("Win");
        /*if (!isPlayingBack)
        {
            StartCoroutine(PlaybackRoutine());
        }*/
    }

    private IEnumerator PlaybackRoutine()
    {
        isPlayingBack = true;

        // Configure camera damping for smooth playback follow
        // if (cinemachineDolly != null)
        // {
        //     hadDampingEnabled = cinemachineDolly.Damping.Enabled;
        //     if (hadDampingEnabled)
        //     {
        //         originalDamping = cinemachineDolly.Damping.Position;
        //     }
            
        //     // Enable damping with smooth values for playback
        //     cinemachineDolly.Damping.Enabled = true;
        //     cinemachineDolly.Damping.Position = playbackDamping;
        // }

        // Disable player input
        if (playerInput != null)
        {
            playerInput.enabled = false;
        }

        // Get recorded states
        List<PlayerReplayRecorder.PlayerState> states = recorder.GetRecordedStates();
        
        if (states.Count == 0)
        {
            Debug.LogWarning("No replay states to play back!");
            FinishPlayback();
            yield break;
        }

        Debug.Log($"Playing back {states.Count} recorded states in reverse over {playbackDuration} seconds");

        // Calculate delay between frames to fit entire playback in desired duration
        float delayBetweenFrames = playbackDuration / states.Count;

        // Play states in reverse order
        for (int i = states.Count - 1; i >= 0; i--)
        {
            PlayerReplayRecorder.PlayerState state = states[i];
            
            // Apply the state
            transform.position = state.position;
            rb.linearVelocity = -state.velocity; // Reverse velocity for visual effect
            transform.localScale = state.scale;

            // Update animator if present
            if (animator != null)
            {
                animator.SetFloat("Speed", Mathf.Abs(state.velocity.x));
                animator.SetFloat("VerticalVelocity", -state.velocity.y); // Reverse for playback
            }

            // Wait calculated delay to fit playback in target duration
            yield return new WaitForSeconds(delayBetweenFrames);
        }

        FinishPlayback();
    }

    private void FinishPlayback()
    {
        isPlayingBack = false;
        
        // Restore original camera damping settings
        if (cinemachineDolly != null)
        {
            if (hadDampingEnabled)
            {
                cinemachineDolly.Damping.Position = originalDamping;
            }
            else
            {
                cinemachineDolly.Damping.Enabled = false;
            }
        }
        
        // Clear the recording for the next loop
        recorder.ClearRecording();
        
        // Re-enable player input
        if (playerInput != null)
        {
            playerInput.enabled = true;
        }

        // Reset velocity
        rb.linearVelocity = Vector2.zero;

        // Signal completion of this reset task
        Globals.ResetTaskCompleted();
        
        Debug.Log("Replay playback finished");
    }

    public bool IsPlayingBack()
    {
        return isPlayingBack;
    }
}
