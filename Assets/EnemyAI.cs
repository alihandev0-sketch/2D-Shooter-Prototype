    using UnityEngine;

    public class EnemyAI : MonoBehaviour
    {
        [Header("Здоровье врага")]
        public float hp = 100f;

        [Header("Настройки движения")]
        public float speed = 3f;
        public float stopDistance = 5f; // Дистанция остановки

        [Header("Настройки стрельбы врага")]
        public float fireRate = 1f; // КД стрельбы
        public GameObject enemyBulletPrefab; 
        public Transform enemyFirePoint;
        public WaveSpawner spawner;

        private Transform player;
        protected  Rigidbody2D rb;
        private float fireTimer = 0f;
        public float stunTime = 0.3f;
        protected  bool isStunned = false;

        public void Knockback(Vector2 force)
        {
            rb.linearVelocity = force;
        }

        // Функция получения урона (для пули и меча игрока)
        public void TakeDamage(float damageAmount)
        {
            hp -= damageAmount;
            Debug.Log($"Враг получил {damageAmount} урона. Осталось HP: {hp}");

            if (hp <= 0)
        {
            Debug.Log("Враг уничтожен!");
        
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddKill();
            }
        
            if (spawner != null)
            {
                spawner.EnemyDied();
            }
        
            Destroy(gameObject);
        }
        }

        protected virtual void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }

        void FixedUpdate()
        {
        if (isStunned)
        {
            return;
        }
            if (player == null) return;

            // Логика движения к игроку (Шаг 3 и 4)
            Vector2 direction = (player.position - transform.position).normalized;
            float distance = Vector2.Distance(transform.position, player.position);

            if (fireTimer > 0) fireTimer -= Time.fixedDeltaTime;

            if (distance > stopDistance)
            {
                // Игрок далеко -> Идем к нему
                rb.linearVelocity = direction * speed;
            }
            else
            {
                // Игрок близко -> Останавливаемся, смотрим и стреляем (Шаг 5)
                rb.linearVelocity = Vector2.zero;
                
                RotateTowardsPlayer(direction);

                if (fireTimer <= 0)
                {
                    EnemyShoot();
                    fireTimer = fireRate;
                }
            }
        }

        

        protected void RotateTowardsPlayer(Vector2 direction)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        void EnemyShoot()
        {
            if (enemyBulletPrefab != null && enemyFirePoint != null)
            {
                GameObject bullet = Instantiate(enemyBulletPrefab, enemyFirePoint.position, enemyFirePoint.rotation);
                Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
                if (bulletRb != null)
                {
                    bulletRb.linearVelocity = enemyFirePoint.right * 12f;
                }
            }
        }
        public void Stun(float time)
{
    isStunned = true;
    Invoke(nameof(Recover), time);
}

void Recover()
{
    isStunned = false;
}
    }


