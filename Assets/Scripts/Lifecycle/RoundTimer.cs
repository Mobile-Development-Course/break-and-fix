using System;
using UnityEngine;
using UnityEngine.UI;

// A 30-second round. When it ends, the big button starts a new one.
public class RoundTimer : MonoBehaviour
{
    [SerializeField] Text timerText;
    [SerializeField] float roundSeconds = 30f;

    DateTime roundStart;

    public bool Running { get; private set; }

    void Start() => StartRound();

    public void StartRound()
    {
        roundStart = DateTime.Now;
        Running = true;
    }

    void Update()
    {
        if (!Running)
            return;

        float left = roundSeconds - (float)(DateTime.Now - roundStart).TotalSeconds;
        if (left <= 0f)
        {
            Running = false;
            timerText.text = "Time's up! Tap to play again";
            return;
        }
        timerText.text = $"Time left: {Mathf.CeilToInt(left)} s";
    }
}
