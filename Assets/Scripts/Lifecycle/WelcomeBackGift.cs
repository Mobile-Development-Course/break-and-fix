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

    void OnApplicationFocus(bool hasFocus)
    {
        if (!started || !hasFocus)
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
