using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class NewEmptyCSharpScript1 : MonoBehaviour
{
    public  float speed = 5f;
    private Rigidbody2D rb;

    [Header("Характеристики игрока")]
    public  float maxHealth = 10000f;
    private float currentHealth;    
    public Slider healthSlider;
    
    [Header("Настройки Рывка")]
    public float DashCooldown = 1f;
    public float DashSpeed = 20f;
    public float DashDuration = 0.2f; // Сколько секунд длится повышенная скорость
    public float normalSpeed;         // Здесь запомним стартовую скорость
    private float dashTimer = 0f;      // Таймер кулдауна
    private bool isDashing = false;    // Флаг, что рывок активен

    [Header("Настройки Меча (ПКМ)")]
    public float attackRange = 2.0f;
    public  float meleeDamage = 2500;
    public float swordCooldown = 0.5f;    
    public float swordActiveTime = 0.1f;
    public float knockbackForce = 10f; 
    public GameObject SwordHitbox;
    public LayerMask enemyLayer; 
    public Transform swordTransform; 

    private Quaternion originalRotation; 

    [Header("Настройки Стрельбы (ЛКМ)")]
    public float bulletSpeed = 15f;
    public GameObject bulletPrefab;
    public float gunCooldown = 0.2f;

    [Header("Точка выстрела")]
    public Transform firePoint;

    private float swordTimer = 0f;
    private float gunTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        normalSpeed = speed; // Запоминаем базовую скорость (например, 5)

        if(healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = maxHealth;
        }
        if(swordTransform != null)
        {
            originalRotation = swordTransform.localRotation;
        }
    }

    void FixedUpdate()
    {
        float moveX = 0f;
        float moveY = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) moveY = 1f;
            if (Keyboard.current.sKey.isPressed) moveY = -1f;
            if (Keyboard.current.aKey.isPressed) moveX = -1f;
            if (Keyboard.current.dKey.isPressed) moveX = 1f;
            
            // Если нажат Shift, запускаем рывок
            if (Keyboard.current.shiftKey.wasPressedThisFrame) Dash();
        }

        Vector2 moveDirection = new Vector2(moveX, moveY).normalized;
        rb.linearVelocity = moveDirection * speed;
    }

    void Update()
    {
        if (swordTimer > 0) swordTimer -= Time.deltaTime;
        if (gunTimer > 0) gunTimer -= Time.deltaTime;
        if (dashTimer > 0) dashTimer -= Time.deltaTime;

        if (Mouse.current == null || Camera.main == null) return;

        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
        Vector2 LookDirector = new Vector2(mouseWorldPos.x - transform.position.x, mouseWorldPos.y - transform.position.y);
        float angle = Mathf.Atan2(LookDirector.y, LookDirector.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        if (Mouse.current.rightButton.wasPressedThisFrame && swordTimer <= 0)
        {
            AttackWithSword();
        }

        if (Mouse.current.leftButton.wasPressedThisFrame && gunTimer <= 0)
        {
            Shoot();
        }
    }

    public void Dash()
    {

        if (dashTimer <= 0 && !isDashing)
        {
            isDashing = true;
            speed = DashSpeed; 
            dashTimer = DashCooldown; 


            Invoke(nameof(ResetSpeed), DashDuration);
        }
    }

    void ResetSpeed()
    {
        speed = normalSpeed; 
        isDashing = false;
    }

    void AttackWithSword()
    {
        swordTimer = swordCooldown;

        if (SwordHitbox != null)
            SwordHitbox.SetActive(true);

        if (swordTransform != null)
            swordTransform.localRotation = originalRotation * Quaternion.Euler(0f, 0f, 90f);

        Invoke(nameof(DisableSword), swordActiveTime);
    }

    void Shoot()
    {
        Debug.Log($"Попытка выстрела! Префаб: {bulletPrefab}, Точка: {firePoint}");

        if (bulletPrefab != null && firePoint != null)
        {
            gunTimer = gunCooldown;
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();

            if (bulletRb != null)
            {
                bulletRb.linearVelocity = firePoint.right * bulletSpeed; 
                Debug.Log("Пуля успешно создана и запущена!");
            }
            else
            {
                Debug.LogWarning("На префабе пули отсутствует компонент Rigidbody2D! Пуля не полетит.");
            }
        }
    }

    public void TakeDamage(float amount)
    {
        if (currentHealth <= 0) return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        
        if (healthSlider != null )
        {
            healthSlider.value = currentHealth;
        }

        if (currentHealth <= 0)
        {
            Debug.Log("Player die game over");

            if (GameManager.Instance != null)
            {
                GameManager.Instance.ShowGameOver();
                Time.timeScale = 0f;
            }

            CancelInvoke(nameof(DisableSword));
            CancelInvoke(nameof(ResetSpeed)); // Отменяем сброс скорости при смерти
            gameObject.SetActive(false);
        }
    }

    public void UpgradeSwordDamage(float bonusDamage)
    {
        meleeDamage += bonusDamage;
        Debug.Log($"Меч улучшен! Новый урон: {meleeDamage}");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }

void DisableSword()
{
    if (SwordHitbox != null)
        SwordHitbox.SetActive(false); 

    if (swordTransform != null)
        swordTransform.localRotation = originalRotation;
}


    
}
