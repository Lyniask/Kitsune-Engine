using UnityEngine;

public class Grunt : Enemy
{
    [Header("Grunt AI")]
    public float moveSpeed = 3f;
    public float attackRange = 1.2f;
    public float attackCooldown = 1.2f;
    public int attackDamage = 1;

    [Header("Hedef")]
    public Transform player;

    private Rigidbody2D rb;
    private float atkTimer;

    protected override void Start()
    {
        base.Start();
        rb = GetComponent<Rigidbody2D>();
        if (player == null)
        {
            var p = GameObject.Find("Inari");
            if (p) player = p.transform;
        }
    }

    void FixedUpdate()
    {
        if (player == null) return;

        float dist = Vector2.Distance(transform.position, player.position);
        atkTimer -= Time.fixedDeltaTime;

        if (dist > attackRange)
        {
            // Inari'ye doğru yürü
            float dir = Mathf.Sign(player.position.x - transform.position.x);
            rb.linearVelocity = new Vector2(dir * moveSpeed, rb.linearVelocity.y);

            // Yön çevir
            transform.localScale = new Vector3(dir > 0 ? 1 : -1, transform.localScale.y, 1);
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

            if (atkTimer <= 0f)
            {
                Attack();
                atkTimer = attackCooldown;
            }
        }
    }

    void Attack()
    {
        Debug.Log("Grunt yumruk attı!");
        // Şimdilik sadece log — Inari'ye hasar Faz 5'te (can sistemi) gelecek
    }
}
