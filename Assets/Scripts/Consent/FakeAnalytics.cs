using System.Collections.Generic;
using UnityEngine;

// Stands in for an analytics SDK. Events wait in a queue and are uploaded every few seconds,
// like real analytics. Every upload goes to the Network Log.
public class FakeAnalytics : MonoBehaviour
{
    const float UploadEvery = 3f;

    [SerializeField] ConsentStore consent;

    readonly List<string> queue = new List<string>();
    bool collecting;
    float nextUpload;

    void Start()
    {
        collecting = consent.Granted == true;
        // Fixed: listen for every change, not just the answer at launch.
        consent.Changed += OnConsentChanged;
        Track("game_started");
    }

    void OnDestroy() => consent.Changed -= OnConsentChanged;

    void OnConsentChanged(bool granted)
    {
        collecting = granted;
        if (!granted)
            queue.Clear();   // events recorded before the "no" must not go out after it
    }

    public void Track(string eventName)
    {
        if (!collecting)
        {
            NetworkLog.Info($"Analytics off: {eventName} not recorded");
            return;
        }
        queue.Add(eventName);
    }

    void Update()
    {
        if (Time.unscaledTime < nextUpload)
            return;
        nextUpload = Time.unscaledTime + UploadEvery;

        if (queue.Count == 0)
            return;
        NetworkLog.Send("ANALYTICS", $"upload {string.Join(", ", queue)} with player ID", true);
        queue.Clear();
    }

    // Asks the server to delete everything it has about this player.
    public void RequestDeletion()
    {
        NetworkLog.Send("ANALYTICS", "delete all data for this player", false);
    }
}
