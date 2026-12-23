using UnityEngine;
using TMPro;

public class PayoutManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text balanceText;
    public TMP_Text resultText;

    [Header("Credit Settings")]
    public int startingBalance = 1000;
    public int spinCost = 10;

    private int balance;

    private void Start()
    {
        balance = startingBalance;
        UpdateBalance();

        resultText.text = "GOOD LUCK!";
    }

    // Check available credits before starting a spin.
    public bool TryStartSpin()
    {
        if (balance < spinCost)
        {
            resultText.text = "OUT OF CREDITS!";
            resultText.color = Color.red;
            return false;
        }

        balance -= spinCost;
        UpdateBalance();

        resultText.text = "SPINNING...";
        resultText.color = Color.white;

        return true;
    }

    // A winning combination requires three identical symbols.
    public void CheckWin(int[] results)
    {
        if (results[0] == results[1] &&
            results[1] == results[2])
        {
            int reward = GetReward(results[0]);

            balance += reward;

            resultText.text = "YOU WIN!\n+" + reward;
            resultText.color = Color.yellow;
        }
        else
        {
            resultText.text = "TRY AGAIN!";
            resultText.color = Color.white;
        }

        UpdateBalance();
    }

    // Rewards correspond to the Symbols array order.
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
        balanceText.text = "Balance: " + balance;
    }
}