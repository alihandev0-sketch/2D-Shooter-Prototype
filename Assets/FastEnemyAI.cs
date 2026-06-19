using UnityEngine;

public class FastEnemyAI : EnemyAI 
{
    [Header("Настройки быстрого врага")]
    public float damage = 20f; 
    public float attackCooldown = 1.5f;

    private float attackTimer = 0.1f;
    private Transform playerTransform;
    private NewEmptyCSharpScript1 playerScript; 

    protected override void Start()
    {
        base.Start(); 
        

        hp = 60f; 


        stopDistance = 0.8f;
        enemyBulletPrefab = null;


        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            playerScript = playerObj.GetComponent<NewEmptyCSharpScript1>();
        }
    }

    void Update()
    {

        if (attackTimer > 0) 
            attackTimer -= Time.deltaTime;
    }

    void FixedUpdate()
    {
        
        if (isStunned || playerTransform == null) return;

        Vector2 direction = (playerTransform.position - transform.position).normalized;
        float distance = Vector2.Distance(transform.position, playerTransform.position);


        RotateTowardsPlayer(direction);

        if (distance > stopDistance)
        {

            rb.linearVelocity = direction * speed;
        }
        else
        {

            rb.linearVelocity = Vector2.zero;


            if (attackTimer <= 0)
            {
                AttackPlayer();
                attackTimer = attackCooldown;
            }
        }
    }

    void AttackPlayer()
    {
        if (playerScript != null)
        {
            Debug.Log($"Быстрый враг нанес {damage} урона игроку!");
            playerScript.TakeDamage(damage); 
        }
    }
}
