using System.Collections;
using UnityEngine;

public class Transition_Fade : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float fadeDuration = 1.0f;

    // Call this method from other scripts to start a fade to black
    public void FadeToBlack()
    {
        StartCoroutine(FadeRoutine(0f, 1f));
    }

    // Call this method to fade back into the game
    public void FadeToClear()
    {
        StartCoroutine(FadeRoutine(1f, 0f));
    }

    private IEnumerator FadeRoutine(float startAlpha, float targetAlpha)
    {
        float timeElapsed = 0f;

        while (timeElapsed < fadeDuration)
        {
            timeElapsed += Time.deltaTime;
            // Smoothly interpolate the alpha value over time
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, timeElapsed / fadeDuration);
            yield return null; // Wait for the next frame
        }

        // Ensure the final value is precisely met
        canvasGroup.alpha = targetAlpha;
    }
}
