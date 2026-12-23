using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LeverController : MonoBehaviour
{
    [Header("Lever Reference")]
    public Image leverImage;

    [Header("Animation Settings")]
    public float pullDistance = 260f;
    public float pullDuration = 0.18f;
    public float returnDuration = 0.3f;
    public float holdDuration = 0.12f;

    private RectTransform leverTransform;
    private Vector2 originalPosition;
    private float leverHeight;
    private bool isAnimating;

    private void Awake()
    {
        leverTransform = leverImage.rectTransform;
        originalPosition = leverTransform.anchoredPosition;
        leverHeight = leverTransform.rect.height;

        // Hide the shaft progressively from the bottom.
        leverImage.type = Image.Type.Filled;
        leverImage.fillMethod = Image.FillMethod.Vertical;
        leverImage.fillOrigin = (int)Image.OriginVertical.Top;
        leverImage.fillAmount = 1f;
    }

    public void PullLever()
    {
        if (isAnimating) return;

        StartCoroutine(AnimateLever());
    }

    private IEnumerator AnimateLever()
    {
        isAnimating = true;

        // Pull down.
        yield return MoveLever(0f, pullDistance, pullDuration);

        yield return new WaitForSeconds(holdDuration);

        // Return to resting position.
        yield return MoveLever(pullDistance, 0f, returnDuration);

        isAnimating = false;
    }

    private IEnumerator MoveLever(
        float start, float end, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.SmoothStep(
                0f, 1f, elapsed / duration
            );

            float distance = Mathf.Lerp(start, end, t);

            UpdateLever(distance);

            yield return null;
        }

        UpdateLever(end);
    }

    private void UpdateLever(float distance)
    {
        // Move without changing the sprite's dimensions.
        leverTransform.anchoredPosition =
            originalPosition + Vector2.down * distance;

        // Hide the portion that passes into the machine.
        leverImage.fillAmount =
            Mathf.Clamp01(1f - distance / leverHeight);
    }
}