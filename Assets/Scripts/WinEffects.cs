using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WinEffects : MonoBehaviour
{
    [Header("UI References")]
    public Image[] winningSymbols;
    public TMP_Text resultText;

    [Header("Effect Settings")]
    public float duration = 1.5f;
    public float pulseStrength = 0.18f;
    public float pulseSpeed = 3f;

    private Vector3[] originalScales;
    private Vector3 originalTextScale;
    private Coroutine activeEffect;

    private void Awake()
    {
        originalScales = new Vector3[winningSymbols.Length];

        for (int i = 0; i < winningSymbols.Length; i++)
        {
            originalScales[i] =
                winningSymbols[i].transform.localScale;
        }

        originalTextScale = resultText.transform.localScale;
    }

    public void PlayWinEffect()
    {
        StopWinEffect();
        activeEffect = StartCoroutine(AnimateWin());
    }

    private IEnumerator AnimateWin()
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            // Create a smooth repeating pulse.
            float pulse = Mathf.Sin(
                elapsed * pulseSpeed * Mathf.PI
            );

            pulse *= pulse;

            float scale = 1f + pulse * pulseStrength;

            // Animate all three matching symbols.
            for (int i = 0; i < winningSymbols.Length; i++)
            {
                winningSymbols[i].transform.localScale =
                    originalScales[i] * scale;
            }

            // Animate the reward message.
            resultText.transform.localScale =
                originalTextScale * (1f + pulse * 0.1f);

            resultText.color = Color.Lerp(
                new Color(1f, 0.84f, 0f),
                Color.white,
                pulse
            );

            yield return null;
        }

        ResetScale();
        resultText.color = new Color(1f, 0.84f, 0f);
        activeEffect = null;
    }

    public void StopWinEffect()
    {
        if (activeEffect != null)
        {
            StopCoroutine(activeEffect);
            activeEffect = null;
        }

        ResetScale();
    }

    private void ResetScale()
    {
        for (int i = 0; i < winningSymbols.Length; i++)
        {
            winningSymbols[i].transform.localScale =
                originalScales[i];
        }

        resultText.transform.localScale = originalTextScale;
    }
}