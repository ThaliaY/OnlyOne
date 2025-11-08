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

    [Header("Scene")]
    public string gameplaySceneName = "HexGridTest";

    private void Start()
    {
        logoScreen.SetActive(false);
        menuScreen.SetActive(false);
        playButton.onClick.AddListener(PlayGame);
        quitButton.onClick.AddListener(QuitGame);

        logo.alpha = 0f;
        StartCoroutine(FadeIn(logo, logoScreen));
        StartCoroutine(wait(2f));
        
    }
    private IEnumerator wait(float sec)
    {
        yield return new WaitForSeconds(sec);
        yield return FadeOut(logo, logoScreen);
        StartCoroutine(FadeIn(menu, menuScreen));
    }

    private void PlayGame()
    {
        StartCoroutine(LoadSceneWithFade());
    }

    private void QuitGame()
    {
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

    private IEnumerator LoadSceneWithFade()
    {
        yield return FadeOut(menu, menuScreen);
        SceneManager.LoadScene("Level");
    }
}