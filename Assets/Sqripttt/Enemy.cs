using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Can")]
    public int maxHealth = 3;
    protected int currentHealth;

    [Header("Görsel")]
    public SpriteRenderer sr;
    public Color hitFlashColor = Color.white;
    public float hitFlashDuration = 0.08f;

    private Color originalColor;

    protected virtual void Start()
    {
        currentHealth = maxHealth;
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        if (sr != null) originalColor = sr.color;
    }

    public virtual void TakeDamage(int dmg)
    {
        currentHealth -= dmg;
        if (sr != null) StartCoroutine(HitFlash());

        if (currentHealth <= 0) Die();
    }

    IEnumerator HitFlash()
    {
        sr.color = hitFlashColor;
        yield return new WaitForSecondsRealtime(hitFlashDuration);
        sr.color = originalColor;
    }

    protected virtual void Die()
    {
        Destroy(gameObject);
    }
}
