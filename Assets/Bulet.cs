using UnityEngine;

public class Bulet : MonoBehaviour
{
    public float speed = 10f;      
    public float damage = 10f;     
    public float lifetime = 3f;    

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();


        rb.linearVelocity = transform.right * speed;

  
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.CompareTag("Enemy"))
        {
            EnemyAI  enemy = collision.GetComponent<EnemyAI >();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            Destroy(gameObject);
        }
        
    }
}