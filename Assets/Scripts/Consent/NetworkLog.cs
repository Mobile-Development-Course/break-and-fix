using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Shows everything the game sends off the phone, at the bottom of the screen.
// Red lines carry personal data (an ad ID or a player ID). Grey lines carry none.
// This script has no bugs: use it as your tool.
public class NetworkLog : MonoBehaviour
{
    const int MaxLines = 16;

    // Static, so lines written before this panel wakes up are not lost.
    static readonly List<string> lines = new List<string>();
    static NetworkLog instance;

    [SerializeField] Text label;

    void Awake()
    {
        instance = this;
        Refresh();
    }

    void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    // Something left the phone. personalData = true when it carries an ID that points at this player.
    public static void Send(string system, string what, bool personalData)
    {
        string color = personalData ? "#FF6B5B" : "#9FB3C8";
        string tag = personalData ? "  [personal data]" : "";
        Add($"<color={color}>→ {system}  {what}{tag}</color>");
    }

    // A note from the game. Nothing left the phone.
    public static void Info(string message) => Add($"<color=#FFE08A>· {message}</color>");

    public static void Clear()
    {
        lines.Clear();
        Refresh();
    }

    static void Add(string line)
    {
        lines.Add($"{Time.realtimeSinceStartup,6:0.0}s  {line}");
        while (lines.Count > MaxLines)
            lines.RemoveAt(0);
        Refresh();
    }

    static void Refresh()
    {
        if (instance != null && instance.label != null)
            instance.label.text = string.Join("\n", lines);
    }
}
