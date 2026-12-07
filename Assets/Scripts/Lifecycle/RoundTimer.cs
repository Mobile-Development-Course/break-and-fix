using UnityEngine;
using UnityEngine.UI;

// A 30-second round. When it ends, the big button starts a new one.
public class RoundTimer : MonoBehaviour
{
    [SerializeField] Text timerText;
    [SerializeField] float roundSeconds = 30f;

    float elapsed;   // FIX 2: game time, which stops while the game is in the background

    public bool Running { get; private set; }

    void Start() => StartRound();

    public void StartRound()
    {
        elapsed = 0f;
        Running = true;
    }

    void Update()
    {
        if (!Running)
            return;

        // DateTime.Now is the wall clock: it kept running during the phone call.
        // Time.deltaTime only counts frames the game actually played.
        elapsed += Time.deltaTime;
        float left = roundSeconds - elapsed;
        if (left <= 0f)
        {
            Running = false;
            timerText.text = "Time's up! Tap to play again";
            return;
        }
        timerText.text = $"Time left: {Mathf.CeilToInt(left)} s";
    }
}
