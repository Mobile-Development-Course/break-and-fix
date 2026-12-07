using UnityEngine;

// Stands in for an ad network SDK. Nothing really leaves the phone: every request goes to the Network Log.
// A personalised ad sends the phone's advertising ID, so it needs a "yes".
// A non-personalised ad sends no ID and is fine without consent.
public class FakeAds : MonoBehaviour
{
    const string AdId = "38400000-8cf0-11bd-b23e-10b96e40000d";

    [SerializeField] ConsentStore consent;

    // Fixed: only a real "yes" counts. Not asked yet (null) means no.
    bool Personalised => consent.Granted == true;

    // A banner loads as soon as the game opens.
    void Start() => LoadAd("banner");

    // "Play a level" shows an ad between levels.
    public void ShowInterstitial() => LoadAd("interstitial");

    void LoadAd(string kind)
    {
        if (Personalised)
            NetworkLog.Send("ADS", $"load {kind}, personalised, ad ID {AdId}", true);
        else
            NetworkLog.Send("ADS", $"load {kind}, not personalised, no ad ID", false);
    }
}
