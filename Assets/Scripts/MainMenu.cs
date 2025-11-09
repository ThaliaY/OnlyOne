using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Buttons")]
    public Button playButton;
    public Button quitButton;
    public Button instructionsButton;

    [Header("Fade Settings")]
    public CanvasGroup logo;
    public GameObject logoScreen;
    public CanvasGroup menu;
    public GameObject menuScreen;
    public float fadeDuration = 0.5f;

    private void Start()
    {
        logoScreen.SetActive(false);
        menuScreen.SetActive(false);
        playButton.onClick.AddListener(PlayGame);
        quitButton.onClick.AddListener(QuitGame);
        instructionsButton.onClick.AddListener(toInfo);

        logo.alpha = 0f;
        StartCoroutine(FadeIn(logo, logoScreen));
        StartCoroutine(flashlogo(2f));
        
    }
    private IEnumerator flashlogo(float sec)
    {
        yield return new WaitForSeconds(sec);
        yield return FadeOut(logo, logoScreen);
        StartCoroutine(FadeIn(menu, menuScreen));
    }

    private void PlayGame()
    {
        SceneManager.LoadScene("Level");
    }

    private void QuitGame()
    {
        PlayerPrefs.SetInt("HighScore", 0);
        Application.Quit();
    }

    private IEnumerator FadeIn(CanvasGroup fading, GameObject screen)
    {
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            fading.alpha = Mathf.Lerp(0, 1, t / fadeDuration);
            screen.SetActive(true);
            yield return null;
        }
    }

    private IEnumerator FadeOut(CanvasGroup fading, GameObject screen)
    {
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            fading.alpha = Mathf.Lerp(1, 0, t / fadeDuration);
            screen.SetActive(true);
            yield return null;
        }
    }

    private void toInfo()
    {
        SceneManager.LoadScene("Instructions");
    }
}