using UnityEngine;
using UnityEngine.UI;

public class SpeedGaugeUI : MonoBehaviour
{
    public Image fill;

    void Update()
    {
        if (KitsuneEngine.I == null || fill == null) return;
        float t = KitsuneEngine.I.speed / KitsuneEngine.I.maxSpeed;
        fill.fillAmount = Mathf.Lerp(fill.fillAmount, t, Time.unscaledDeltaTime * 10f);
    }
}
