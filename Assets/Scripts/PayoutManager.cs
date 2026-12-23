using UnityEngine;
using TMPro;

public class PayoutManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text balanceText;
    public TMP_Text resultText;

    [Header("Button References")]
    public GameObject spinButton;
    public GameObject restartButton;

    [Header("Credit Settings")]
    public int startingBalance = 1000;
    public int spinCost = 10;

    private int balance;
    private WinEffects winEffects;
    private void Start()
    {
        winEffects = GetComponent<WinEffects>();
        RestartGame();
    }

    // Deduct credits before starting a spin.
    public bool TryStartSpin()
    {
        if (balance < spinCost)
        {
            ShowGameOver();
            return false;
        }
        winEffects.StopWinEffect();
        balance -= spinCost;
        UpdateBalance();

        resultText.text = "SPINNING...";
        resultText.color = Color.white;

        return true;
    }

    // Evaluate the outcome after all reels stop.
    public void CheckWin(int[] results)
    {
        if (results[0] == results[1] &&
            results[1] == results[2])
        {
            int reward = GetReward(results[0]);

            balance += reward;

            resultText.text = "YOU WIN!\n+" + reward;
            resultText.color = Color.yellow;
            winEffects.PlayWinEffect();
            GetComponent<SlotAudio>().PlayWin();
        }
        else
        {
            resultText.text = "TRY AGAIN!";
            resultText.color = Color.white;
        }

        UpdateBalance();

        // Check credits after awarding any winnings.
        if (balance < spinCost)
        {
            ShowGameOver();
        }
    }

    // Return the reward for each matching combination.
    private int GetReward(int symbolIndex)
    {
        switch (symbolIndex)
        {
            case 0: return 500; // Seven
            case 1: return 100; // Cherry
            case 2: return 150; // Bell
            case 3: return 200; // BAR
            default: return 0;
        }
    }

    private void UpdateBalance()
    {
        balanceText.text = $"BALANCE\n{balance:N0}";
    }

    // Replace the spin button with the restart button.
    private void ShowGameOver()
    {
        resultText.text = "OUT OF\nCREDITS!";
        resultText.color = Color.red;

        spinButton.SetActive(false);
        restartButton.SetActive(true);
    }

    // Reset the virtual balance and game interface.
    public void RestartGame()
    {
        balance = startingBalance;

        UpdateBalance();

        resultText.text =
    $"<size=32>SPIN COST: {spinCost}</size>\n" +
    "<size=44><color=#FFD700>GOOD LUCK!</color></size>";
        resultText.color = Color.white;

        spinButton.SetActive(true);
        restartButton.SetActive(false);
    }
}