using UnityEngine;

public class SwordHitbox : MonoBehaviour
{
    public float knockbackForce = 7f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            EnemyAI enemy = collision.GetComponent<EnemyAI>();
            if (enemy != null)
            {
                NewEmptyCSharpScript1 player = FindAnyObjectByType<NewEmptyCSharpScript1>();
                float finalDamage = player != null ? player.meleeDamage : 25f; // 25 — дефолт если игрок не найден
                
                enemy.TakeDamage(finalDamage);
                
                Vector2 dir = (enemy.transform.position - transform.position).normalized;
                enemy.Knockback(dir * knockbackForce);
                enemy.Stun(0.3f);
            }
        }

        if (collision.CompareTag("EnemyBullet"))
        {
            Rigidbody2D bulletRb = collision.GetComponent<Rigidbody2D>();
            if (bulletRb != null)
            {
                bulletRb.linearVelocity = -bulletRb.linearVelocity;
                collision.tag = "Bullet";
                collision.transform.rotation *= Quaternion.Euler(0f, 0f, 180f);
            }
        }
    }
}