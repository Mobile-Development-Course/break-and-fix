using System.IO;
using UnityEngine;
using UnityEngine.UI;

// The Settings area: change your answer, delete your data, and a test button that fakes a new install.
public class PrivacySettings : MonoBehaviour
{
    [SerializeField] ConsentStore consent;
    [SerializeField] FakeAnalytics analytics;
    [SerializeField] FakeCloudSave cloud;
    [SerializeField] LevelGame game;
    [SerializeField] Text shareLabel;

    void Start()
    {
        consent.Changed += OnConsentChanged;
        ShowLabel();
    }

    void OnDestroy() => consent.Changed -= OnConsentChanged;

    void OnConsentChanged(bool granted) => ShowLabel();

    // "Share my data: ON / OFF"
    public void ToggleShare() => consent.Set(consent.Granted != true);

    // "Delete my data"
    public void DeleteMyData()
    {
        // Fixed: stop collecting first, so nothing new goes out after the delete request.
        consent.Set(false);
        analytics.RequestDeletion();
        // Fixed: the cloud copy is the player's data too. Without this, it loads again on the next launch.
        cloud.DeleteAll();
        game.ClearLocalProgress();
        NetworkLog.Send("ACCOUNT", "delete this player's account", false);
        NetworkLog.Info("Data deleted. Stop and press Play to open the game again.");
    }

    // "Fresh install (test)": wipes everything on this computer, like uninstalling the game.
    public void FreshInstall()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        if (File.Exists(FakeCloudSave.ServerFile))
            File.Delete(FakeCloudSave.ServerFile);
        NetworkLog.Clear();
        NetworkLog.Info("Everything wiped. Stop and press Play: that is a first launch.");
    }

    void ShowLabel()
    {
        string state = consent.Granted == null ? "not asked" : consent.Granted.Value ? "ON" : "OFF";
        shareLabel.text = $"Share my data: {state}";
    }
}
