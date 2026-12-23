using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SlotMachineManager : MonoBehaviour
{
    [Header("Reel Configuration")]
    public Image[] reels;
    public Sprite[] symbols;

    [Header("Animation Settings")]
    public float spinDuration = 1.5f;
    public float reelDelay = 0.5f;
    public float spinSpeed = 8f;

    private bool isSpinning;
    private PayoutManager payoutManager;
    private LeverController leverController;
    private SlotAudio slotAudio;
    private Image[] extraSymbols;
    private int[] results;

    private const float SymbolSpacing = 230f;

    private void Start()
    {
        payoutManager = GetComponent<PayoutManager>();
        leverController = GetComponent<LeverController>();
        slotAudio = GetComponent<SlotAudio>();
        {
            extraSymbols = new Image[reels.Length];
            results = new int[reels.Length];

            // Create an additional symbol for continuous scrolling.
            for (int i = 0; i < reels.Length; i++)
            {
                extraSymbols[i] = Instantiate(
                    reels[i], reels[i].transform.parent
                );

                extraSymbols[i].name = "ScrollingSymbol";
                extraSymbols[i].gameObject.SetActive(false);
            }
        }
    }
    public void Spin()
    {
        // Prevent overlapping spins.
        if (isSpinning) return;

        if (!payoutManager.TryStartSpin()) return;

        isSpinning = true;

        leverController.PullLever();
        slotAudio.PlayLever();

        // Determine the outcome before starting the animation.
        for (int i = 0; i < reels.Length; i++)
        {
            results[i] = Random.Range(0, symbols.Length);
        }

        StartCoroutine(SpinReels());
    }

    private IEnumerator SpinReels()
    {
        int completedReels = 0;

        for (int i = 0; i < reels.Length; i++)
        {
            float duration = spinDuration + i * reelDelay;

            StartCoroutine(AnimateReel(
                i, duration, () => completedReels++
            ));
        }

        // Wait until every reel finishes.
        yield return new WaitUntil(
      () => completedReels == reels.Length
  );

        // Evaluate the result after all reels stop.
        payoutManager.CheckWin(results);

        isSpinning = false;
    }

    private IEnumerator AnimateReel(
        int index, float duration, System.Action onComplete)
    {
        Image current = reels[index];
        Image next = extraSymbols[index];

        next.gameObject.SetActive(true);

        float elapsed = 0f;
        int totalSteps = Mathf.Max(
            2, Mathf.RoundToInt(spinSpeed * duration)
        );

        int previousStep = -1;

        while (elapsed < duration)
        {
            float progress = elapsed / duration;

            // Ease-out curve for gradual deceleration.
            float eased = 1f - Mathf.Pow(1f - progress, 2f);

            float movement = eased * totalSteps;
            int step = Mathf.FloorToInt(movement);
            float offset = (movement - step) * SymbolSpacing;

            if (step != previousStep)
            {
                if (previousStep >= 0)
                {
                    current.sprite = next.sprite;
                }

                next.sprite = step >= totalSteps - 1
                    ? symbols[results[index]]
                    : symbols[Random.Range(0, symbols.Length)];

                previousStep = step;
            }

            // Move the current symbol downwards.
            current.rectTransform.anchoredPosition =
                new Vector2(0, -offset);

            // Bring the next symbol in from above.
            next.rectTransform.anchoredPosition =
                new Vector2(0, SymbolSpacing - offset);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Align the final symbol precisely in the center.
        current.sprite = symbols[results[index]];
        current.rectTransform.anchoredPosition = Vector2.zero;

        next.gameObject.SetActive(false);

        // Play a stop sound for each completed reel.
        slotAudio.PlayStop();

        onComplete?.Invoke();
    }
}