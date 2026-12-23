using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonAnimator : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler
{
    [Header("Animation Settings")]
    public float hoverScale = 1.05f;
    public float pressedScale = 0.92f;
    public float animationSpeed = 15f;

    private Vector3 originalScale;
    private Vector3 targetScale;
    private bool isHovered;

    private void Awake()
    {
        originalScale = transform.localScale;
        targetScale = originalScale;
    }

    private void Update()
    {
        // Smoothly transition between button states.
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            1f - Mathf.Exp(-animationSpeed * Time.unscaledDeltaTime)
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        targetScale = originalScale * hoverScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        targetScale = originalScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        targetScale = originalScale * pressedScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        targetScale = isHovered
            ? originalScale * hoverScale
            : originalScale;
    }

    private void OnDisable()
    {
        // Reset when switching between Spin and Restart.
        transform.localScale = originalScale;
        targetScale = originalScale;
        isHovered = false;
    }
}