using System;
using UnityEngine;
using UnityEngine.UnityConsent;   // Unity 6.2+

// Keeps the player's privacy answer.
// Granted: null = not asked yet, true = said yes, false = said no.
// One answer covers analytics and personalised ads in this small game.
public class ConsentStore : MonoBehaviour
{
    const string Key = "consent_data";

    public bool? Granted { get; private set; }

    // Fires every time the player changes the answer.
    public event Action<bool> Changed;

    void Awake()
    {
        if (PlayerPrefs.HasKey(Key))
            Granted = PlayerPrefs.GetInt(Key) == 1;

        ApplyToUnity();
        NetworkLog.Info(Granted == null ? "Consent: not asked yet" : $"Consent loaded: {(Granted.Value ? "yes" : "no")}");
    }

    public void Set(bool granted)
    {
        Granted = granted;
        PlayerPrefs.SetInt(Key, granted ? 1 : 0);   // Fixed: the same key Awake reads
        PlayerPrefs.Save();

        ApplyToUnity();
        NetworkLog.Info($"Consent set: {(granted ? "yes" : "no")}");
        Changed?.Invoke(granted);
    }

    // Tells Unity's own services (Analytics and others) the same answer.
    void ApplyToUnity()
    {
        ConsentState state = EndUserConsent.GetConsentState();
        ConsentStatus status = Granted == true ? ConsentStatus.Granted : ConsentStatus.Denied;
        state.AnalyticsIntent = status;
        state.AdsIntent = status;
        EndUserConsent.SetConsentState(state);
    }
}
