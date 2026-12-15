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

    // FIX 1: on a phone the game is usually killed, not closed, and OnApplicationQuit never comes.
    // Save every time the game loses focus or goes to the background: it may never come back.
    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
            Save();
    }

    void OnApplicationPause(bool paused)
    {
        if (paused)
            Save();
    }

    // Still useful in the Editor and on desktop, where quitting is real.
    void OnApplicationQuit() => Save();

    void Save()
    {
        PlayerPrefs.SetInt(CoinsKey, Coins);
        PlayerPrefs.Save();   // write to disk now, not "later"
    }

    void UpdateText() => coinText.text = $"Coins: {Coins}";
}
