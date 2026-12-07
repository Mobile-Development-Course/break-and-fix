using UnityEngine;
using UnityEngine.UI;

// A tiny tap game: tap the big button to earn coins before the round ends.
// The coins are the player's progress, so they must survive anything the phone does to the game.
public class LifecycleGame : MonoBehaviour
{
    const string CoinsKey = "lifecycle.coins";

    [SerializeField] Text coinText;
    [SerializeField] RoundTimer timer;

    public int Coins { get; private set; }

    void Awake()
    {
        Coins = PlayerPrefs.GetInt(CoinsKey, 0);
        UpdateText();
    }

    // The big button.
    public void Tap()
    {
        if (!timer.Running)
        {
            timer.StartRound();
            return;
        }
        AddCoins(1);
    }

    public void AddCoins(int amount)
    {
        Coins += amount;
        UpdateText();
    }

    // The small "Reset" button.
    public void ResetCoins()
    {
        Coins = 0;
        PlayerPrefs.DeleteKey(CoinsKey);
        PlayerPrefs.Save();
        UpdateText();
    }

    // Save the coins when the game closes.
    void OnApplicationQuit()
    {
        PlayerPrefs.SetInt(CoinsKey, Coins);
        PlayerPrefs.Save();
    }

    void UpdateText() => coinText.text = $"Coins: {Coins}";
}
