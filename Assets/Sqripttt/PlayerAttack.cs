using UnityEngine;
using Unity.Cinemachine; // Eğer hata verirse: using Cinemachine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Saldırı Noktası")]
    public Transform attackPoint;
    public LayerMask enemyLayer;

    [Header("Kombo Ayarları")]
    public int[] comboDamage = { 1, 1, 2 };
    public float[] comboRange = { 1.0f, 1.1f, 1.4f };
    public float[] comboCooldown = { 0.25f, 0.28f, 0.45f };
    public float comboWindow = 0.6f;

    [Header("Hit Feedback")]
    public float[] hitStopDuration = { 0.04f, 0.05f, 0.10f };
    public float[] shakeForce = { 0.3f, 0.4f, 0.8f };

    private int comboIndex;
    private float cdTimer;
    private float windowTimer;
    private CinemachineImpulseSource impulse;

    void Start()
    {
        impulse = GetComponent<CinemachineImpulseSource>();
    }

    void Update()
    {
        if (cdTimer > 0f) cdTimer -= Time.deltaTime;

        if (comboIndex > 0)
        {
            windowTimer -= Time.deltaTime;
            if (windowTimer <= 0f) comboIndex = 0;
        }

        if (Input.GetKeyDown(KeyCode.J) || Input.GetMouseButtonDown(0))
        {
            if (cdTimer <= 0f) DoAttack();
        }
    }

    void DoAttack()
    {
        int dmg = comboDamage[comboIndex];
        float dmgMul = (KitsuneEngine.I != null) ? KitsuneEngine.I.DamageMultiplier : 1f;
        dmg = Mathf.RoundToInt(dmg * dmgMul);
        float range = comboRange[comboIndex];
        float cd = comboCooldown[comboIndex];
        float stop = hitStopDuration[comboIndex];
        float force = shakeForce[comboIndex];

        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, range, enemyLayer);

        if (hits.Length > 0)
        {
            Debug.Log($"Vuruş #{comboIndex + 1} bağlandı! Hasar: {dmg}");

            if (HitStop.I != null) HitStop.I.Freeze(stop);
            if (impulse != null) impulse.GenerateImpulse(Vector3.one * force);

            bool isFinisher = (comboIndex == comboDamage.Length - 1);
            if (KitsuneEngine.I != null) KitsuneEngine.I.AddHit(isFinisher);

            foreach (var hit in hits)
            {
                var enemy = hit.GetComponent<Enemy>();
                if (enemy != null) enemy.TakeDamage(dmg);
            }
        }
        else
        {
            Debug.Log($"Vuruş #{comboIndex + 1} havaya gitti");
        }

        comboIndex++;
        if (comboIndex >= comboDamage.Length) comboIndex = 0;
        cdTimer = cd;
        windowTimer = comboWindow;
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        float r = (comboIndex < comboRange.Length) ? comboRange[comboIndex] : comboRange[0];
        Gizmos.DrawWireSphere(attackPoint.position, r);
    }
}
