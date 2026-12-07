using UnityEngine;
using UnityEngine.UI;

// Players who leave the game and come back get a small "welcome back" gift.
public class WelcomeBackGift : MonoBehaviour
{
    [SerializeField] LifecycleGame game;
    [SerializeField] Text toast;
    [SerializeField] int giftCoins = 10;
    [SerializeField] float toastSeconds = 2.5f;

    bool started;
    float hideToastAt;

    void Start() => started = true;

    // FIX 3: focus is lost for the notification shade, a permission dialog or the keyboard,
    // while the game is still on screen. Only a pause means the player really left the game.
    void OnApplicationPause(bool paused)
    {
        if (!started || paused)
            return;

        game.AddCoins(giftCoins);
        toast.text = $"Welcome back! +{giftCoins} coins";
        toast.enabled = true;
        hideToastAt = Time.unscaledTime + toastSeconds;
    }

    void Update()
    {
        if (toast.enabled && Time.unscaledTime > hideToastAt)
            toast.enabled = false;
    }
}
