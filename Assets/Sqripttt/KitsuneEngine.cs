using UnityEngine;

public class KitsuneEngine : MonoBehaviour
{
    public static KitsuneEngine I;

    [Header("Hız (0-100)")]
    public float speed = 0f;
    public float maxSpeed = 100f;

    [Header("Kazançlar")]
    public float gainPerHit = 8f;
    public float gainPerFinisher = 15f;

    [Header("Düşüşler")]
    public float decayPerSecond = 5f;     // vuruş yapmazsan saniyede düşüş
    public float lossOnDamage = 25f;    // hasar alınca düşüş (Faz 5'te)

    [Header("Kuyruk Eşikleri")]
    public float[] tailThresholds = { 30f, 60f, 90f };

    public int CurrentTails { get; private set; }
    private float lastSpeed;

    void Awake() { I = this; }

    void Update()
    {
        // Pasif düşüş
        if (speed > 0f) speed -= decayPerSecond * Time.deltaTime;
        speed = Mathf.Clamp(speed, 0f, maxSpeed);

        // Kuyruk sayısını güncelle
        int tails = 0;
        for (int i = 0; i < tailThresholds.Length; i++)
            if (speed >= tailThresholds[i]) tails = i + 1;

        if (tails != CurrentTails)
        {
            CurrentTails = tails;
            Debug.Log($"🦊 Kuyruk: {CurrentTails}");
        }

        lastSpeed = speed;
    }

    public void AddHit(bool isFinisher)
    {
        speed += isFinisher ? gainPerFinisher : gainPerHit;
        speed = Mathf.Clamp(speed, 0f, maxSpeed);
    }

    public void OnPlayerHurt()
    {
        speed -= lossOnDamage;
        speed = Mathf.Clamp(speed, 0f, maxSpeed);
    }
    // Pasif buff'lar — her kuyruk +%10 hız ve hasar
    public float MoveSpeedMultiplier => 1f + 0.10f * CurrentTails;
    public float DamageMultiplier => 1f + 0.10f * CurrentTails;

}
