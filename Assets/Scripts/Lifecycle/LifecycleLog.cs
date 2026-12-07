using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

// Shows every lifecycle message the game gets, with the time, at the bottom of the screen.
// The lines are written to a file straight away, so after the game is killed and opened again
// you can still read how the last run ended. This script has no bugs: use it as your tool.
public class LifecycleLog : MonoBehaviour
{
    const int MaxLines = 14;

    [SerializeField] Text label;

    readonly List<string> lines = new List<string>();
    string path;

    void Awake()
    {
        path = Path.Combine(Application.persistentDataPath, "lifecycle-log.txt");
        if (File.Exists(path))
        {
            lines.AddRange(File.ReadAllLines(path));
            lines.Add("---- the game started again ----");
        }
        Add("Awake");
    }

    void OnApplicationFocus(bool hasFocus) => Add($"OnApplicationFocus({hasFocus.ToString().ToLower()})");
    void OnApplicationPause(bool pauseStatus) => Add($"OnApplicationPause({pauseStatus.ToString().ToLower()})");
    void OnApplicationQuit() => Add("OnApplicationQuit");

    // The small "Clear log" button.
    public void Clear()
    {
        lines.Clear();
        Add("Log cleared");
    }

    void Add(string message)
    {
        lines.Add($"{DateTime.Now:HH:mm:ss}  {message}");
        while (lines.Count > MaxLines)
            lines.RemoveAt(0);

        File.WriteAllLines(path, lines);
        if (label != null)
            label.text = string.Join("\n", lines);
    }
}
