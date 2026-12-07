using UnityEngine;

// The first-launch question. Shown only while the player hasn't answered.
public class ConsentPopup : MonoBehaviour
{
    [SerializeField] ConsentStore consent;
    [SerializeField] GameObject panel;

    void Start() => panel.SetActive(consent.Granted == null);

    public void Yes() => Answer(true);
    public void No() => Answer(false);

    void Answer(bool granted)
    {
        consent.Set(granted);
        panel.SetActive(false);
    }
}
