using UnityEngine;
using UnityEngine.UI;

public class ButtonSoundPlayer : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip clickSound;
    public void PlayClickSound()
    {
        if (audioSource != null && clickSound != null)
        {
            Debug.Log("Attempting to play: " + clickSound.name); // ADD THIS LINE
            audioSource.PlayOneShot(clickSound);
        }
        else
        {
            Debug.LogError("Missing Audio Source or Click Sound on button: " + gameObject.name); // ADD THIS LINE
        }
    }
}