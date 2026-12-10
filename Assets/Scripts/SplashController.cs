using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SplashController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Slider loadingBar;

    [Header("Settings")]
    [SerializeField] private float splashDuration = 3f;
    [SerializeField] private string nextSceneName = "MainMenu";

    private void Start()
    {
        StartCoroutine(LoadNextSceneRoutine());
    }

    private IEnumerator LoadNextSceneRoutine()
    {
        float elapsedTime = 0f;

        while (elapsedTime < splashDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsedTime / splashDuration);

            if (loadingBar != null)
            {
                loadingBar.value = progress;
            }

            yield return null;
        }

        // Pindah ke scene berikutnya setelah loading selesai
        SceneManager.LoadScene(nextSceneName);
    }
}