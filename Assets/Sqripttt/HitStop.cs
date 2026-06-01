using System.Collections;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    public static HitStop I;
    void Awake() { I = this; }

    public void Freeze(float duration)
    {
        StopAllCoroutines();
        StartCoroutine(Co(duration));
    }

    IEnumerator Co(float d)
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(d);
        Time.timeScale = 1f;
    }
}
