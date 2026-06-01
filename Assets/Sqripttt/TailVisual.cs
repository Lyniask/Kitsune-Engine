using UnityEngine;

public class TailVisual : MonoBehaviour
{
    public GameObject[] tails; // Tail1, Tail2, Tail3 sırayla

    void Update()
    {
        if (KitsuneEngine.I == null) return;
        int count = KitsuneEngine.I.CurrentTails;

        for (int i = 0; i < tails.Length; i++)
        {
            bool shouldShow = i < count;
            if (tails[i].activeSelf != shouldShow)
                tails[i].SetActive(shouldShow);
        }
    }
}
