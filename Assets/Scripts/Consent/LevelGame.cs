using UnityEngine;
using UnityEngine.UI;

// The "game": one button that finishes a level. Progress is kept on the phone and in the cloud.
public class LevelGame : MonoBehaviour
{
    const string LevelKey = "level";

    [SerializeField] Text levelText;
    [SerializeField] FakeAnalytics analytics;
    [SerializeField] FakeAds ads;
    [SerializeField] FakeCloudSave cloud;

    int level;

    void Start()
    {
        level = PlayerPrefs.GetInt(LevelKey, 1);
        Show();
        // Cloud progress arrives a moment later, like a real network call.
        Invoke(nameof(SyncFromCloud), 1f);
    }

    void SyncFromCloud()
    {
        if (cloud.TryLoad(out int cloudLevel) && cloudLevel > level)
        {
            level = cloudLevel;
            PlayerPrefs.SetInt(LevelKey, level);
            Show();
        }
    }

    // The green "Play a level" button.
    public void PlayLevel()
    {
        level++;
        PlayerPrefs.SetInt(LevelKey, level);
        PlayerPrefs.Save();
        Show();

        analytics.Track($"level_complete_{level - 1}");
        cloud.Save(level);
        ads.ShowInterstitial();
    }

    // Forgets the progress kept on this phone.
    public void ClearLocalProgress()
    {
        PlayerPrefs.DeleteKey(LevelKey);
        PlayerPrefs.Save();
        level = 1;
        Show();
    }

    void Show() => levelText.text = $"Level {level}";
}
