using UnityEngine;
using System.Collections;

/// <summary>
/// Optional: Applies screen distortion during replay playback
/// Attach this to your main camera and reference PlayerReplayPlayer
/// </summary>
[RequireComponent(typeof(Camera))]
public class ReplayScreenDistortion : MonoBehaviour
{
    [Header("References")]
    public PlayerReplayPlayer replayPlayer;

    [Header("Distortion Settings")]
    [Tooltip("Enable/disable chromatic aberration effect")]
    public bool enableChromaticAberration = true;
    
    [Tooltip("Strength of chromatic aberration (0-1)")]
    [Range(0f, 1f)]
    public float chromaticAberrationStrength = 0.3f;

    [Tooltip("Enable/disable vignette effect")]
    public bool enableVignette = true;
    
    [Tooltip("Strength of vignette darkening (0-1)")]
    [Range(0f, 1f)]
    public float vignetteStrength = 0.5f;

    [Tooltip("Add a color tint during playback")]
    public bool enableColorTint = true;
    
    [Tooltip("Color to tint the screen")]
    public Color tintColor = new Color(0.7f, 0.8f, 1f, 0.3f); // Slight blue tint

    private Material distortionMaterial;
    private bool isDistorting = false;

    private void Awake()
    {
        // Create the distortion material with a simple shader
        Shader shader = Shader.Find("Hidden/ReplayDistortion");
        if (shader == null)
        {
            Debug.LogWarning("ReplayDistortion shader not found. Screen distortion will not work. You need to create the shader.");
            enabled = false;
            return;
        }
        
        distortionMaterial = new Material(shader);
    }

    private void Update()
    {
        if (replayPlayer != null)
        {
            isDistorting = replayPlayer.IsPlayingBack();
        }
    }

    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (distortionMaterial != null && isDistorting)
        {
            // Set shader properties
            distortionMaterial.SetFloat("_ChromaticAberration", 
                enableChromaticAberration ? chromaticAberrationStrength : 0f);
            distortionMaterial.SetFloat("_Vignette", 
                enableVignette ? vignetteStrength : 0f);
            distortionMaterial.SetColor("_TintColor", 
                enableColorTint ? tintColor : Color.clear);
            
            Graphics.Blit(source, destination, distortionMaterial);
        }
        else
        {
            // No distortion, just pass through
            Graphics.Blit(source, destination);
        }
    }

    private void OnDestroy()
    {
        if (distortionMaterial != null)
        {
            Destroy(distortionMaterial);
        }
    }
}
